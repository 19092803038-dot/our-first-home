using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using W=System.Windows;
using WC=System.Windows.Controls;
using WM=System.Windows.Media;
using WH=System.Windows.Forms.Integration;
partial class Love {
 // The MP4's presentation clock drives both sound and picture. WinForms only
 // touches the overlay. In particular, no frame decoding in the game loop.
 sealed class Reel : IDisposable {
  public readonly bool finale;
  public readonly string asset;
  public const double Duration=1210.0/60;
  public bool finished,visible;
  public string error;
  public double position;
#if !TEST
  readonly Love owner;
  public WC.MediaElement screen;
  WH.ElementHost surface;
  WC.Border badge,pause,veil;
  string path;
  double wait,previous;
  bool started,ready,closed,hold;
  static WC.Border Caption(string text,bool middle){
   return new WC.Border{
    Child=new WC.TextBlock{Text=text,FontFamily=new WM.FontFamily("Microsoft YaHei UI"),
     FontSize=middle?20:15,FontWeight=W.FontWeights.Medium,Foreground=new WM.SolidColorBrush(WM.Color.FromRgb(255,239,217))},
    Background=new WM.SolidColorBrush(WM.Color.FromArgb(176,52,35,54)),
    CornerRadius=new W.CornerRadius(15),Padding=new W.Thickness(18,8,18,8),
    HorizontalAlignment=middle?W.HorizontalAlignment.Center:W.HorizontalAlignment.Right,
    VerticalAlignment=middle?W.VerticalAlignment.Center:W.VerticalAlignment.Top,
    Margin=middle?new W.Thickness(0):new W.Thickness(0,23,26,0),
    Cursor=System.Windows.Input.Cursors.Hand};
  }
  public Reel(Love game,bool last){
   owner=game;finale=last;asset=last?"ending":"opening";
   try{
    path=Path.Combine(Path.GetTempPath(),"OurFirstHome-"+Guid.NewGuid().ToString("N")+".mp4");
    using(var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read))
    using(var source=Res(asset))source.CopyTo(file);
    var root=new WC.Grid{Background=WM.Brushes.Black,Focusable=false};
    screen=new WC.MediaElement{LoadedBehavior=WC.MediaState.Manual,UnloadedBehavior=WC.MediaState.Manual,
      Stretch=WM.Stretch.Uniform,Focusable=false,Volume=1,ScrubbingEnabled=true,
      IsMuted=owner.mute&&owner.musicOff};
    badge=Caption(last?"Esc    跳过动画":"Esc    跳过片头",false);
    pause=Caption("空格    继续播放",true);pause.Visibility=W.Visibility.Collapsed;
    veil=new WC.Border{IsHitTestVisible=false,Background=new WM.SolidColorBrush(WM.Color.FromRgb(255,232,206)),Opacity=0};
    root.Children.Add(screen);root.Children.Add(badge);root.Children.Add(pause);root.Children.Add(veil);
    root.MouseMove+=(s,e)=>owner.showControls=2.3f;
    badge.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;owner.EndFilm();};
    root.MouseLeftButtonUp+=(s,e)=>{if(owner.paused)owner.PauseFilm(false);else owner.showControls=2.3f;};
    screen.MediaOpened+=(s,e)=>{if(!closed){ready=true;wait=0;}};
    screen.MediaEnded+=(s,e)=>{if(!closed)finished=true;};
    screen.MediaFailed+=(s,e)=>{if(!closed)error=e.ErrorException.Message;};
    surface=new WH.ElementHost{BackColor=Color.Black,TabStop=false,Visible=false,Dock=DockStyle.Fill,Child=root};
    root.PreviewKeyDown+=(s,e)=>{
     if(e.IsRepeat)return;
     if(e.Key==System.Windows.Input.Key.Escape){e.Handled=true;owner.EndFilm();}
     if(e.Key==System.Windows.Input.Key.Space||e.Key==System.Windows.Input.Key.Enter){
      e.Handled=true;owner.PauseFilm(!owner.paused);}
    };
    owner.Controls.Add(surface);
    screen.Source=new Uri(path,UriKind.Absolute);
    screen.Pause();
   }catch(Exception e){error=e.Message;}
  }
  public void Advance(float dt){
   if(error!=null){finished=true;return;}
   if(!visible){surface.Show();surface.BringToFront();visible=true;}
   if(!started&&ready&&!hold){screen.Play();started=true;}
   position=screen.Position.TotalSeconds;
   if(position>previous+.0001){previous=position;wait=0;}else if(!hold)wait+=dt;
   if(wait>7){error="无法启动视频解码。";finished=true;}
   if(position>=Duration-.06&&wait>.24)finished=true;
   double a=hold?1:owner.Smooth(owner.showControls/.32f);
   if(badge.Opacity!=a){badge.Opacity=a;badge.IsHitTestVisible=a>.05;}
   screen.IsMuted=owner.mute&&owner.musicOff;
  }
  public void Fade(double amount){if(veil==null)return;pause.Visibility=badge.Visibility=W.Visibility.Collapsed;veil.Opacity=amount;}
  public void Pause(bool value){
   hold=value;
   if(screen==null)return;
   pause.Visibility=value?W.Visibility.Visible:W.Visibility.Collapsed;
   badge.Opacity=1;badge.IsHitTestVisible=true;
   if(started&&!finished){if(value)screen.Pause();else screen.Play();}
  }
  public void Dispose(){
   closed=true;
   if(screen!=null){screen.Close();screen.Source=null;}
   if(surface!=null){surface.Hide();owner.Controls.Remove(surface);surface.Child=null;surface.Dispose();}
   if(path!=null)try{File.Delete(path);}catch(IOException){}catch(UnauthorizedAccessException){}
  }
#else
  // Deterministic game simulation. Production playback is checked separately.
  public Reel(Love game,bool last){
   finale=last;asset=last?"ending":"opening";error=null;
   using(var src=Res(asset))using(var br=new BinaryReader(src)){
    if(src.Length<1000000)throw new InvalidDataException(asset);
    src.Position=4;if(new string(br.ReadChars(4))!="ftyp")throw new InvalidDataException(asset);
   }
  }
  public void Pause(bool p){}
  public void Fade(double a){}
  public void Advance(float dt){visible=true;position+=dt;finished=position>=Duration;}
  public void Dispose(){}
#endif
 }
 Reel movie;
 float reelLead,showControls;
 static readonly RectangleF SkipZone=new RectangleF(838,18,144,43);
 void BeginFilm(bool finale=false){
  if(movie!=null||Switching)return;
  keys.Clear();hover=-1;Cursor=Cursors.Default;
  reelLead=.34f;showControls=2.85f;movie=new Reel(this,finale);
 }
 void PauseFilm(bool value){
  if(movie==null||Switching)return;
  paused=value;showControls=1.6f;movie.Pause(value);
 }
 void EndFilm(){
  if(movie==null||Switching)return;
  movie.Pause(true);paused=false;
  Enter(movie.finale?10:1);
 }
 void CloseFilm(){
  if(movie==null)return;
  var old=movie;movie=null;old.Dispose();
  Invalidate();
 }
 void FilmTick(float dt){
  if(reelLead>0){reelLead-=dt;if(reelLead>0)return;}
  showControls=Math.Max(0,showControls-dt);
  movie.Advance(dt);
  if(movie.finished)EndFilm();
 }
 void DrawFilm(){
  if(reelLead>0){
   if(movie.finale){Place(8,0);Arena();}else PaintMenu();
   Rect(0,0,1000,560,BGC(0x000000,(int)(255*Smooth(1-reelLead/.34f))));
  }else Rect(0,0,1000,560,Color.Black);
  Curtain();
 }
}
