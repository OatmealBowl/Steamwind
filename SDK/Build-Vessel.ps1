#Requires -Version 7
[CmdletBinding()]
param(
 [Parameter(Mandatory)][string]$Project,
 [Parameter(Mandatory)][string]$Managed,
 [Parameter(Mandatory)][string]$Core,
 [Parameter(Mandatory)][string]$Steamwind,
 [switch]$Bench,
 [switch]$Record
)
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $Project).Path
$Managed=(Resolve-Path -LiteralPath $Managed).Path
$Core=(Resolve-Path -LiteralPath $Core).Path
$Steamwind=(Resolve-Path -LiteralPath $Steamwind).Path
$name=[IO.File]::ReadAllText("$root/Assembly.txt").Trim()
if($name -cnotmatch '^[A-Za-z][A-Za-z0-9_]{1,35}$' -or $name -in 'Steamwind','Puffin','VirtualFireman','BepInEx'){throw 'Check Assembly.txt'}
$drawing=[IO.File]::ReadAllText("$root/Launch.json") |ConvertFrom-Json -AsHashtable
if($drawing.Id -in 'net.steampacket.puffin','net.steampacket.steamwind','net.steampacket.virtualfireman'){throw 'Choose an original plugin ID.'}
if(!$drawing.Id -or $drawing.Api -ne 1 -or $drawing.Scene -notin 1..254){throw 'Invalid identity, API or scene. Check Launch.json.'}
& "$PSScriptRoot/Tools/Check-Scene.ps1" -Scene $drawing.Scene -Slots $drawing.Slots -Id $drawing.Id
$list="$root/RequiredMounts.txt"
if(Test-Path -LiteralPath $list -PathType Leaf){
 $mounts=@([IO.File]::ReadAllLines($list) | ForEach-Object { $_.Trim() } | Where-Object { $_ })
 if(!$mounts.Count){throw 'Declare at least one mount in RequiredMounts.txt.'}
}else{
 Write-Warning 'No RequiredMounts.txt. Checking only the five original template lookups. Add any custom lookups to a project list.'
 $mounts=@('vertical','cylinder','tiller','screw','controls')
}
foreach($socket in $mounts){
 if($socket -cnotin $drawing.Mounts.Id){throw "Missing mount $socket in Launch.json. Check RequiredMounts.txt and client lookups."}
}
$client=[IO.File]::ReadAllText("$root/Client.cs")
if(!$client.Contains('"'+$drawing.Id+'"')){throw 'Client and definition IDs must agree.'}
if($client -match 'BepInDependency\s*\(\s*"net\.steampacket\.steamwind"\s*,\s*"(\d+\.\d+\.\d+)"' -and [version]$Matches[1] -lt [version]'0.6.1'){
 throw 'Update the Steamwind dependency in Client.cs to 0.6.1 and review the API guide before rebuilding.'
}
foreach($lib in "$Managed/Assembly-CSharp.dll","$Managed/UnityEngine.CoreModule.dll","$Managed/Crest.dll","$Core/BepInEx.dll","$Core/0Harmony.dll",$Steamwind){
 if(!(Test-Path -LiteralPath $lib -PathType Leaf)){throw "Reference missing $lib"}
}
$version=[Reflection.AssemblyName]::GetAssemblyName($Steamwind)
if($version.Name -cne 'Steamwind' -or $version.Version -lt [version]'0.6.0.0'){throw 'Reference Steamwind.dll from Steamwind 0.6.1 or later.'}
if($version.Version -ne [version]'0.6.0.0'){Write-Warning 'This kit was tested with Steamwind 0.6.1. Recheck API and save compatibility.'}
$file=[Diagnostics.FileVersionInfo]::GetVersionInfo($Steamwind)
if([version]::new($file.FileMajorPart,$file.FileMinorPart,$file.FileBuildPart,$file.FilePrivatePart) -lt [version]'0.6.1.0'){
 throw 'Use Steamwind 0.6.1 or later. Older runtimes share the same assembly identity but lack the engineering watch.'
}
$compiler=@(dotnet --list-sdks | ForEach-Object {
 if($_ -match '^(\d+\.\d+\.\d+) \[(.+)\]$' -and [version]$Matches[1] -ge [version]'8.0.100'){
  $candidate=Join-Path $Matches[2] "$($Matches[1])/Roslyn/bincore/csc.dll"
  if(Test-Path -LiteralPath $candidate){$candidate}
 }
})|Select-Object -First 1
if(!$compiler){throw 'Install .NET SDK 8 or later and place dotnet on PATH.'}
$refs=@(Get-ChildItem -LiteralPath $Managed -File | Where-Object Name -Match '^(mscorlib|System|System.Core|System.Xml|netstandard|UnityEngine(\..+)?|Assembly-CSharp|Crest|Oculus.VR|TextMeshPro|Unity.TextMeshPro)\.dll$'|Sort-Object Name|ForEach-Object FullName)
$refs+=("$Core/BepInEx.dll","$Core/0Harmony.dll",$Steamwind)
$arguments=@('/nologo','/noconfig','/nostdlib+','/optimize+','/deterministic+','/langversion:9.0')
foreach($lib in $refs){$arguments+="/reference:$lib"}
$sources=@(Get-ChildItem -LiteralPath $root -File -Filter '*.cs'|Sort-Object Name|ForEach-Object FullName)
if($Record){$arguments+='/define:STEAMWIND_RECORD';$sources+="$PSScriptRoot/Tools/Recorder.cs"}
# A new staging folder for each build prevents old files entering a new package.
$build=Join-Path $root ('build/'+[guid]::NewGuid().ToString('N'))
$parts="BepInEx/plugins/$name"
$folder="$build/$parts"
[IO.Directory]::CreateDirectory($folder)|Out-Null
& dotnet $compiler @arguments /target:library "/out:$folder/$name.dll" @sources | Out-Host
if($LASTEXITCODE){throw "Compilation failed. No package at $build."}
Copy-Item -LiteralPath "$root/Launch.json" -Destination $folder
foreach($notice in 'MIT.txt','Acknowledgement.txt'){
 Copy-Item -LiteralPath "$PSScriptRoot/LICENSES/$notice" -Destination $folder
}
if($Bench){
 & dotnet $compiler @arguments /target:exe "/out:$build/Bench.exe" "$PSScriptRoot/Tools/Bench.cs" "$PSScriptRoot/Tools/TwinDriver.cs" "$PSScriptRoot/Tools/EngineeringWatch.cs" "$root/Outfit.cs" "/main:Survey" | Out-Host
 if($LASTEXITCODE){throw 'Bench compilation failed'}
 & "$build/Bench.exe" $Steamwind $Managed $Core $folder @mounts |ForEach-Object {Write-Host $_}
 if($LASTEXITCODE){throw 'Offline machinery test failed. Check temperatures, inventory and boiler calibration.'}
}
$zip="$build/$name.zip"
$archive=[IO.Compression.ZipFile]::Open($zip,[IO.Compression.ZipArchiveMode]::Create)
try{
 foreach($file in "$name.dll",'Launch.json','MIT.txt','Acknowledgement.txt'){
  $entry=$archive.CreateEntry("$parts/$file")
  $entry.LastWriteTime=[DateTimeOffset]'2000-01-01T00:00:00+00:00'
  $source=[IO.File]::OpenRead("$folder/$file")
  try{$stream=$entry.Open();try{$source.CopyTo($stream)}finally{$stream.Dispose()}}finally{$source.Dispose()}
 }
}finally{$archive.Dispose()}
$hash=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash
"$hash  $name.zip"|Set-Content -LiteralPath "$build/$name.sha256" -Encoding ascii
[pscustomobject]@{Name=$name;Id=$drawing.Id;Scene=$drawing.Scene;Archive=$zip;Sha256=$hash;PluginDirectory=$folder}
