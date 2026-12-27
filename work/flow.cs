using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;
partial class Love {
 readonly Bitmap coverArt=new Bitmap(Res("menu"));
 int menuChoice=0,hover=-1;
 float[] buttonLight=new float[4];
 bool keyboardMenu;
 static readonly RectangleF[] Buttons={new RectangleF(756,329,195,52),new RectangleF(759,397,188,51),new RectangleF(538,329,195,52),new RectangleF(541,397,188,51)};
 PointF Pos(int cx,int cy){
  float k=Math.Min(ClientSize.Width/1000f,ClientSize.Height/560f);
  return new PointF((cx-ClientSize.Width*.5f)/k+500,(cy-ClientSize.Height*.5f)/k+280);}
 int ButtonAt(PointF p){for(int j=0;j<Buttons.Length;j++)if(Buttons[j].Contains(p))return j;return -1;}
 void Listen(){
  MouseMove+=(o,e)=>{
   if(movie!=null){showControls=2;Cursor=SkipZone.Contains(Pos(e.X,e.Y))?Cursors.Hand:Cursors.Default;return;}
   if(scene!=0||Switching||paused)return;
   if(gallery){albumOver=AlbumHit(Pos(e.X,e.Y));Cursor=albumOver>=0?Cursors.Hand:Cursors.Default;return;}
   keyboardMenu=false;hover=ButtonAt(Pos(e.X,e.Y));if(hover>=0)menuChoice=hover;
   Cursor=hover>=0&&(hover!=2||HasSave)?Cursors.Hand:Cursors.Default;};
  MouseLeave+=(o,e)=>{albumOver=hover=-1;Cursor=Cursors.Default;};
  MouseClick+=(o,e)=>{
   if(e.Button!=MouseButtons.Left||Switching)return;
   var pt=Pos(e.X,e.Y);
   if(movie!=null){if(SkipZone.Contains(pt))EndFilm();else if(paused)PauseFilm(false);else showControls=2;return;}
   if(paused)return;
   if(Defeated){if(new RectangleF(362,322,276,45).Contains(pt))RetryAfterLoss();else if(new RectangleF(424,369,152,28).Contains(pt))Enter(0);return;}
   if(scene==0){if(gallery){AlbumClick(AlbumHit(pt));return;}int b=ButtonAt(pt);if(b>=0)SelectMenu(b);return;}
   if(scene==12){if(new RectangleF(90,445,188,40).Contains(pt)){if(!CompleteBook&&retrace!=null)GoBackForMemory();else Use();}else if(new RectangleF(293,445,179,40).Contains(pt))Enter(0);return;}
   if(talk.Count==0)return;
   if(editing&&back==0){
    if(pt.Y<465||pt.Y>526||pt.X<190||pt.X>873)return;
    answer=pt.X<533?0:1;reading=100;}
   Use();};
 }
 void SelectMenu(int which){
  if(Switching||scene!=0)return;
  if(which==1){Close();return;}
  if(which==2){if(HasSave){Sound(3);ResumeGame();}return;}
  if(which==3){OpenAlbum();return;}
  if(which==0&&movie==null){
#if !TEST
    if(HasSave){
      keys.Clear();
      if(MessageBox.Show(this,"重新开始会更新当前关卡存档，已解锁的相册照片会保留。\n\n从故事开头重新开始吗？","请多关照",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
    }
#endif
    Sound(3);BeginFilm();}}
 bool MenuKeys(Keys k){
  if(scene!=0||paused)return false;
  if(gallery){AlbumKey(k);return true;}
  bool vertical=k==Keys.Down||k==Keys.S||k==Keys.Up||k==Keys.W;
  bool horizontal=k==Keys.Left||k==Keys.Right||k==Keys.A||k==Keys.D;
  if(vertical||horizontal||k==Keys.Tab){
   keyboardMenu=true;hover=-1;
   if(k==Keys.Tab){do menuChoice=(menuChoice+1)%4;while(menuChoice==2&&!HasSave);}
   else{menuChoice^=vertical?1:2;if(menuChoice==2&&!HasSave)menuChoice=vertical?0:3;}
  }
  else if(k==Keys.Enter||k==Keys.E||k==Keys.Space)SelectMenu(keyboardMenu?menuChoice:0);
  return true;}
 void PaintMenu(){
  PaintCoverArt();
  for(int i=0;i<4;i++){
   var r=Buttons[i];float q=buttonLight[i];if(i>=2)ExtraChoice(i,r);if(i==2&&!HasSave)continue;
   if(q>.01f){Card(r.X+1,r.Y+1,r.Width-2,r.Height-2,BGC(0xffdfc4,(int)(q*49)),16);
    using(var line=new Pen(BGC(0xffefdb,(int)(225*q)),1.5f)){
     g.DrawLine(line,r.X+13,r.Y+1,r.Right-13,r.Y+1);g.DrawLine(line,r.X+13,r.Bottom-2,r.Right-13,r.Bottom-2);}
    var st=g.Save();g.TranslateTransform(r.X-19+2*Sin(time*4),r.Y+25);g.ScaleTransform(q,q);HeartSymbol(0,0,8,rose,cream);g.Restore(st);}}
  for(int i=0;i<12;i++){float q=Sin(time*1.7f+i*3.2f);if(q>0)Star(362+i*139%603,38+i*53%245,2.1f*q,Color.FromArgb((int)(q*163),cream));}
  if(gallery){PaintAlbum();return;}
  Scrap(540,477,190,31,BGC(0x422e4d,166));Txt("已收集  "+AlbumCount+" / 5",635,482,14,cream,true);
  if(best>0){Scrap(754,477,201,31,BGC(0x422e4d,172));Txt("最高分   "+best,763,484,13,cream);for(int j=0;j<3;j++)Medal(892+21*j,492,8,j<Stars(best));}
 }
 // Scene hand-off: cover the previous frame, swap only under opaque ink, then reveal.
 int destination=-1,sourceScene=-1;float fadeTime,down,up,hold;bool swapped,skipCuts=false;
 bool Switching{get{return destination>=0;}}
 int ScoreScene{get{return movie!=null?-1:scene==8&&hearts>=Shield?-1:scene>=10&&!CompleteBook?13:scene;}}
 void StartTransition(int n){
  if(Switching)return;
  if(skipCuts||sourceScene==-1){sourceScene=n;LoadScene(n);return;}
  destination=n;sourceScene=scene;fadeTime=0;swapped=false;keys.Clear();Cursor=Cursors.Default;
  bool quick=scene==n||n==0||n==2||n==7;
  down=quick?.26f:n==10?.65f:.5f;up=quick?.4f:n>=10?.87f:.64f;hold=quick?.07f:n==4||n==5||n==6||n==8||n==11?.69f:.16f;
 }
 void TransitionTick(float dt){
  fadeTime+=dt;if(swapped)sceneAge+=dt;
  if(movie!=null&&!swapped)movie.Fade(Smooth(fadeTime/down));
  if(!swapped&&fadeTime>=down){
   swapped=true;LoadScene(destination);
   if(scene==0){menuChoice=0;keyboardMenu=false;hover=-1;Array.Clear(buttonLight,0,buttonLight.Length);gallery=albumZoom=false;}
  }
  if(swapped&&fadeTime>=down+hold+up){destination=-1;keys.Clear();}
 }
 void Curtain(){
  if(!Switching)return;
  float opacity=swapped?1-Smooth((fadeTime-down-hold)/up):Smooth(fadeTime/down);
  bool warm=destination==1||destination>=10&&CompleteBook;
  Rect(0,0,1000,560,BGC(warm?0xffe8ce:0x2e223e,(int)(255*opacity)));
  if(hold>.45f){
   string place=destination==4?"账 单 街 道":destination==5?"债 务 高 塔":destination==6?"等 等 我":destination==8?"同 心 一 击":CompleteBook?"回 到 家 了":"星 期 日   ·   六 点 四 十";
   int alpha=(int)(255*Smooth((fadeTime-down+.23f)/.48f)*Smooth((down+hold+.37f-fadeTime)/.49f));
   var fg=Color.FromArgb(alpha,warm?sepia:cream);
   Txt(place,500,254+6*(1-opacity),30,fg,true,true);
   Stroke(361,305,476,305,1,fg);Stroke(524,305,639,305,1,fg);
   Star(500,305,6,fg);}
 }
}
