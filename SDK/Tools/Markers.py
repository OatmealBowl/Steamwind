# SPDX-License-Identifier: GPL-3.0-or-later
# Copyright 2026 OatmealBowl
# See LICENSES/Blender.md and LICENSES/GPL.txt
"""Blender background-only construction plan. See Guides/Workshop.md."""
from pathlib import Path
import json
import sys
import math

import bpy


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def xyz(point):
    return (point.get("X", 0), point.get("Z", 0), point.get("Y", 0))


def create(drawing, target):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    scene = bpy.context.scene
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1
    scene["vessel_id"] = drawing["Id"]
    scene["scene_index"] = int(drawing["Scene"])
    scene["origin"] = "X starboard, Y forward, Z up. Origin at design datum."

    def group(name):
        child = bpy.data.collections.new(name)
        scene.collection.children.link(child)
        return child

    def mark(group, name, point, style, size):
        ob = bpy.data.objects.new(name, None)
        ob.empty_display_type = style
        ob.empty_display_size = size
        ob.location = xyz(point)
        ob.show_name = True
        ob.show_in_front = True
        group.objects.link(ob)
        return ob

    grid = group("01 | Reference • fit your own geometry")
    beam, length = drawing["Beam"], drawing["Length"]
    limits = mark(grid, "Length and beam", {}, "CUBE", 1)
    limits.scale = (beam/2, length/2, .38)
    mark(grid, "Bow +Y", {"Z": length/2}, "ARROWS", .25)
    mark(grid, "Datum", {}, "CIRCLE", .4)
    group("02 | Your launch")
    mounts = group("03 | Attachment points")
    probes = group("04 | Buoyancy")
    for p in drawing["Mounts"]:
        ob = mark(mounts, p["Id"], p, "ARROWS", .25)
        ob["mount_id"] = p["Id"]
    for i,p in enumerate(drawing["Probes"]):
        ob = mark(probes, f"B{i+1:02d}", p, "SPHERE", .075)
        ob["probe_index"] = i
        ob["weight"] = float(p["Weight"])
    bpy.ops.wm.save_as_mainfile(filepath=str(target), compress=True, check_existing=False)


def export(drawing, target):
    scene = bpy.context.scene
    if scene.get("vessel_id") != drawing["Id"] or scene.get("scene_index") != drawing["Scene"]:
        raise ValueError("Open the matching launch construction plan first")
    if scene.unit_settings.scale_length != 1:
        raise ValueError("Use one metre per unit")
    mounts = {m["Id"]:m for m in drawing["Mounts"]}
    probes = dict(enumerate(drawing["Probes"]))
    for ob in scene.objects:
        if "mount_id" in ob:
            point = mounts.pop(ob["mount_id"])
        elif "probe_index" in ob:
            point = probes.pop(ob["probe_index"])
            weight = float(ob["weight"])
            if not 0 < weight <= 10000:
                raise ValueError("Invalid weight of " + ob.name)
            point["Weight"] = weight
        else:
            continue
        x,z,y = ob.matrix_world.translation
        if not all(math.isfinite(c) for c in (x,y,z)):
            raise ValueError("Invalid location " + ob.name)
        point.update(X=round(x,6), Y=round(y,6), Z=round(z,6))
    if mounts or probes:
        raise ValueError("Missing a mount or probe")
    with target.open("x", encoding="utf-8") as out:
        json.dump(drawing, out, indent=2, allow_nan=False)
        out.write("\n")


if not bpy.app.background:
    raise RuntimeError("Use the background instructions in Guides/Workshop.md")
mode, source, output = sys.argv[sys.argv.index("--")+1:]
source,output = Path(source).resolve(),Path(output).resolve()
if output.exists():
    raise FileExistsError(f"Choose a fresh output path: {output}")
if mode=="new" and output.suffix==".blend":
    create(read(source),output)
elif mode=="export" and output.suffix==".json":
    export(read(source),output)
else:
    raise ValueError("Expected new drawing.json fresh.blend or export drawing.json fresh.json")
print("Wrote",output)
