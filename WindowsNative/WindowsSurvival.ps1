Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
[xml]$xaml = @'
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" Title="Windows-Survival" Width="1000" Height="720" MinWidth="760" MinHeight="560" WindowStartupLocation="CenterScreen" Background="#17231B" Foreground="White">
<Grid Margin="12"><Grid.RowDefinitions><RowDefinition Height="Auto"/><RowDefinition Height="*"/><RowDefinition Height="Auto"/></Grid.RowDefinitions>
<Border Grid.Row="0" Background="#26392B" CornerRadius="8" Padding="12" Margin="0,0,0,10"><DockPanel><TextBlock Text="WINDOWS-SURVIVAL" FontSize="20" FontWeight="Bold" Foreground="#D8E9B5"/><TextBlock x:Name="Stats" Text="Камни: 0   Ветки: 0" FontSize="15" HorizontalAlignment="Right"/></DockPanel></Border>
<Border Grid.Row="1" Background="#527B43" CornerRadius="8" ClipToBounds="True"><Canvas x:Name="World" Focusable="True"/></Border>
<TextBlock Grid.Row="2" Margin="4,10,4,0" Text="WASD / стрелки — движение   E — собрать ресурс   Esc — выход" Foreground="#D5DFC9" FontSize="14"/>
</Grid></Window>
'@
$reader=New-Object System.Xml.XmlNodeReader $xaml
$window=[Windows.Markup.XamlReader]::Load($reader)
$canvas=$window.FindName("World"); $stats=$window.FindName("Stats")
$script:p=[pscustomobject]@{X=800.0;Y=600.0;Speed=190.0}
$script:keys=@{}; $script:rocks=0; $script:branches=0
$script:items=New-Object System.Collections.ArrayList
$script:worldW=1600.0; $script:worldH=1200.0
$rng=New-Object System.Random 27
for($i=0;$i -lt 95;$i++){[void]$script:items.Add([pscustomobject]@{Kind="tree";X=(35+$rng.Next(0,1530));Y=(35+$rng.Next(0,1130));Taken=$false})}
for($i=0;$i -lt 42;$i++){
 [void]$script:items.Add([pscustomobject]@{Kind="rock";X=(70+$rng.Next(0,1460));Y=(70+$rng.Next(0,1060));Taken=$false})
 [void]$script:items.Add([pscustomobject]@{Kind="branch";X=(70+$rng.Next(0,1460));Y=(70+$rng.Next(0,1060));Taken=$false})
}
function Shape([string]$type,[double]$x,[double]$y,[double]$w,[double]$h,[string]$color){
 if($type -eq "ellipse"){$s=New-Object Windows.Shapes.Ellipse}else{$s=New-Object Windows.Shapes.Rectangle}
 $s.Width=$w;$s.Height=$h;$s.Fill=$color
 [Windows.Controls.Canvas]::SetLeft($s,$x);[Windows.Controls.Canvas]::SetTop($s,$y);[void]$canvas.Children.Add($s)
}
function Draw {
 $canvas.Children.Clear()
 $cw=[Math]::Max(1,$canvas.ActualWidth);$ch=[Math]::Max(1,$canvas.ActualHeight)
 $cx=[Math]::Max(0,[Math]::Min($script:worldW-$cw,$script:p.X-$cw/2))
 $cy=[Math]::Max(0,[Math]::Min($script:worldH-$ch,$script:p.Y-$ch/2))
 for($i=0;$i -lt 75;$i++){Shape "ellipse" ((($i*173)%1600)-$cx) ((($i*97)%1200)-$cy) 3 3 "#638A50"}
 foreach($r in $script:items){
  if($r.Taken){continue};$x=$r.X-$cx;$y=$r.Y-$cy
  if($x -lt -40 -or $y -lt -40 -or $x -gt $cw+40 -or $y -gt $ch+40){continue}
  switch($r.Kind){
   "tree" {Shape "ellipse" ($x-17) ($y-13) 34 34 "#214B2C";Shape "ellipse" ($x-12) ($y-9) 24 24 "#2D6337";Shape "rect" ($x-4) ($y+12) 8 15 "#765033"}
   "rock" {Shape "ellipse" ($x-8) ($y-6) 17 13 "#92999A";Shape "ellipse" ($x-4) ($y-5) 7 5 "#B8BDBB"}
   "branch" {Shape "rect" ($x-10) ($y-2) 20 5 "#A77A48"}
  }
 }
 Shape "ellipse" ($cw/2-11) ($ch/2-11) 22 22 "#E7D7A6"
 Shape "ellipse" ($cw/2-4) ($ch/2-6) 8 8 "#26352A"
 $stats.Text="Камни: $script:rocks   Ветки: $script:branches"
}
function Collect {
 $near=$null;$best=48.0
 foreach($r in $script:items){
  if($r.Taken -or $r.Kind -eq "tree"){continue}
  $d=[Math]::Sqrt([Math]::Pow($r.X-$script:p.X,2)+[Math]::Pow($r.Y-$script:p.Y,2))
  if($d -lt $best){$best=$d;$near=$r}
 }
 if($null -ne $near){$near.Taken=$true;if($near.Kind -eq "rock"){$script:rocks++}else{$script:branches++};Draw}
}
$window.Add_KeyDown({param($sender,$e);$k=$e.Key.ToString();$script:keys[$k]=$true;if($k -eq "E"){Collect};if($k -eq "Escape"){$window.Close()}})
$window.Add_KeyUp({param($sender,$e);$script:keys[$e.Key.ToString()]=$false})
$window.Add_ContentRendered({$canvas.Focus()|Out-Null;Draw})
$timer=New-Object Windows.Threading.DispatcherTimer
$timer.Interval=[TimeSpan]::FromMilliseconds(16);$script:last=[DateTime]::UtcNow
$timer.Add_Tick({
 $now=[DateTime]::UtcNow;$dt=[Math]::Min(0.05,($now-$script:last).TotalSeconds);$script:last=$now
 $dx=0.0;$dy=0.0
 if($script:keys["W"] -or $script:keys["Up"]){$dy--};if($script:keys["S"] -or $script:keys["Down"]){$dy++}
 if($script:keys["A"] -or $script:keys["Left"]){$dx--};if($script:keys["D"] -or $script:keys["Right"]){$dx++}
 if($dx -ne 0 -or $dy -ne 0){$len=[Math]::Sqrt($dx*$dx+$dy*$dy);$dx/=$len;$dy/=$len
 $script:p.X=[Math]::Max(12,[Math]::Min(1588,$script:p.X+$dx*$script:p.Speed*$dt))
 $script:p.Y=[Math]::Max(12,[Math]::Min(1188,$script:p.Y+$dy*$script:p.Speed*$dt));Draw}
})
$timer.Start();[void]$window.ShowDialog();$timer.Stop()
