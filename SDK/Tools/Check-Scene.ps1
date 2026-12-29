# Warn on known conflicts without reassigning a scene or modifying a save.
param([int]$Scene,[int]$Slots=1,[string]$Id)
if ($Slots -lt 1 -or $Scene -lt 1 -or $Scene+$Slots-1 -gt 254) {
    throw 'The full native scene range must fit within 1 to 254.'
}
$end=$Scene+$Slots-1
if ($Scene -le 241 -and $end -ge 241 -and $Id -cne 'example.works.eider') {
    Write-Warning 'Scene 241 belongs to the optional Eider example. Avoid that combination.'
}
if ($Scene -le 247 -and $end -ge 243) {
    Write-Warning 'Puffin reserves 243 through 247 including its mooring lines. Use a separate profile or choose an unused range before first launch. Never combine these reservations.'
}
if ($Scene -le 248 -and $end -ge 248 -and $Id -cne 'example.works.minnow') {
    Write-Warning 'Scene 248 belongs to the optional TV-01 Minnow example. Avoid that combination.'
}
if ($Scene -le 249 -and $end -ge 249) {
    Write-Warning 'Scene 249 can conflict with ShipShape. Verify all loaded scene reservations.'
}
