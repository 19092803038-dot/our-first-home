param([string]$ff='ffmpeg')
$ErrorActionPreference='Stop'
Set-Location -LiteralPath $PSScriptRoot
$base=$PSScriptRoot
# Per-source interpolation: never synthesize motion across the edit.
1..16 | ForEach-Object -Parallel {
 $exe=$using:ff; $dir=$using:base; $j=$_-1
 $i=1+[int][Math]::Floor($j/4);$k=$j%4
 $start=60*$k;$left=[Math]::Max($start-4,0);$right=$start+64
 $drop=($start-$left)*5/2;$frames=if($k -eq 3){155}else{150};$end=$drop+$frames
 $out="$dir/part$i-$k.yuv"
 $filters="trim=start_frame=${left}:end_frame=${right},setpts=PTS-STARTPTS,tpad=stop_mode=clone:stop=6,minterpolate=fps=60:mi_mode=mci:me_mode=bidir:mc_mode=obmc:me=epzs:mb_size=16:search_param=24:vsbmc=1:scd_threshold=6,trim=start_frame=${drop}:end_frame=${end},setpts=N/(60*TB),tpad=stop_mode=clone:stop=4"
 & $exe -nostdin -y -v error -threads 2 -i "$dir/work/intro$i.mp4" -map 0:v:0 -vf $filters -an -pix_fmt yuv420p -f rawvideo -threads 1 -r 60 -frames:v $frames $out
 if($LASTEXITCODE -or (Get-Item $out).Length -ne ($frames*1382400)){throw "Frame interpolation failed for reel $i part $k, code $LASTEXITCODE"}
 Write-Output "Part $i.$k ready"
} -ThrottleLimit 8

function Film([int]$a,[int]$b,[string]$name,[string]$v1,[string]$v2){
 $snd="[1:a]aresample=44100,apad,atrim=end_sample=444675,asetpts=N/SR/TB,volume=$v1,afade=in:d=0.012,afade=out:st=10.06:d=0.023[a];[2:a]aresample=44100,apad,atrim=end_sample=444675,asetpts=N/SR/TB,volume=$v2,afade=in:d=0.015,afade=out:st=10.045:d=0.038[b];[a][b]concat=n=2:v=0:a=1[s]"
 & $ff -nostdin -v error -y -f rawvideo -framerate 60 -video_size 1280x720 -pixel_format yuv420p -i "concat:part$a-0.yuv|part$a-1.yuv|part$a-2.yuv|part$a-3.yuv|part$b-0.yuv|part$b-1.yuv|part$b-2.yuv|part$b-3.yuv" -i "work/intro$a.mp4" -i "work/intro$b.mp4" -filter_complex $snd -map 0:v:0 -map "[s]" -vf "format=nv12" -c:v h264_mf -b:v 10500k -g 60 -c:a aac -b:a 192k -movflags +faststart -metadata title="$name" "work/$name.mp4"
 if($LASTEXITCODE){throw "Could not encode $name"}
}
Film 1 2 'opening' '-7dB' '-3.3dB'
Film 3 4 'ending' '1.8dB' '-3.7dB'
Get-Item work/opening.mp4,work/ending.mp4|Format-Table Name,Length


