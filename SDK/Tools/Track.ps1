#Requires -Version 7
# Consecutive owned, aboard samples only. Input is the optional observer's CSV.
param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference='Stop'
$rows=@(Import-Csv -LiteralPath $Path)
if($rows.Count -lt 2 -or $null -eq $rows[0].chart_x){throw 'Expected an observation CSV with at least two readings.'}
$previous=$null
[double]$distance=0
[double]$seconds=0
[double]$wall=0
[double]$maxRoll=0
[long]$frames=0
[int]$legs=0
[int]$breaks=0
foreach($row in $rows){
 if($row.owned -ne 'True' -or $row.aboard -ne 'True'){
  $previous=$null
  continue
 }
 if($previous){
  $clock=[double]$row.real_s-[double]$previous.real_s
  $time=[double]$row.engine_s-[double]$previous.engine_s
  $dx=[double]$row.chart_x-[double]$previous.chart_x
  $dz=[double]$row.chart_z-[double]$previous.chart_z
  $step=[Math]::Sqrt($dx*$dx+$dz*$dz)
  if($clock -gt 0 -and $time -gt 0 -and $step/$time -le 25){
   $legs++
   $wall+=$clock
   $seconds+=$time
   $distance+=$step
   $frames+=[long]$row.frames-[long]$previous.frames
   # Count both endpoints, including the first sample after boarding or a gap.
   $maxRoll=[Math]::Max($maxRoll,[Math]::Abs([double]$previous.roll_deg))
   $maxRoll=[Math]::Max($maxRoll,[Math]::Abs([double]$row.roll_deg))
  }else{$breaks++}
 }
 $previous=$row
}
if(!$legs){throw 'No consecutive running observations while aboard and owned.'}
[pscustomobject]@{
 Intervals=$legs;Excluded=$breaks;ObservedMeters=[math]::Round($distance,2)
 RealSeconds=[math]::Round($wall,2);EngineSeconds=[math]::Round($seconds,2)
 EnginePerReal=[math]::Round($seconds/$wall,3);AverageFPS=[math]::Round($frames/$wall,1)
 PeakSampledRollDegrees=[math]::Round($maxRoll,1)
}
