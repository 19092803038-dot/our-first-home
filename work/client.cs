using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
partial class Love {
[DllImport("user32.dll")]static extern bool SetProcessDPIAware();
[DllImport("winmm.dll")]static extern uint timeBeginPeriod(uint n);
[DllImport("winmm.dll")]static extern uint timeEndPeriod(uint n);
#if TEST
string record=Path.GetFullPath(Path.Combine("work","test-profile","score.txt"));
#else
string record=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"OurFirstHome","score.txt");
#endif
void SaveBest(){
#if !TEST
try{Directory.CreateDirectory(Path.GetDirectoryName(record));File.WriteAllText(record,best.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
#endif
}
protected override void OnPaint(PaintEventArgs e){
 var gr=e.Graphics;gr.Clear(ink);float scale=Math.Min(ClientSize.Width/1000f,ClientSize.Height/560f);if(scale<=0)return;
 gr.TranslateTransform((ClientSize.Width-1000*scale)/2,(ClientSize.Height-560*scale)/2);gr.ScaleTransform(scale,scale);gr.SetClip(new Rectangle(0,0,1000,560));PaintGame(gr);}
System.Windows.Forms.Timer tick=new System.Windows.Forms.Timer();
Love(){
 KeyPreview=true;Text="请多关照   ·   第一章   我们的第一个家";DoubleBuffered=true;ResizeRedraw=true;StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.None;
 int w=Math.Min(1440,Math.Min(Screen.PrimaryScreen.WorkingArea.Width-80,(Screen.PrimaryScreen.WorkingArea.Height-100)*100/56));
 ClientSize=new Size(w,w*56/100);MinimumSize=new Size(690,412);Assets();InitSound();
 try{if(File.Exists(record))int.TryParse(File.ReadAllText(record),out best);}catch(IOException){}catch(UnauthorizedAccessException){}
#if !TEST
 RestoreFiles();
#endif
 Enter(0);InitMusic();Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 var physical=new HashSet<Keys>();KeyDown+=(o,e)=>{if(physical.Add(e.KeyCode)){keys.Add(e.KeyCode);Press(e.KeyCode);}e.SuppressKeyPress=true;};KeyUp+=(o,e)=>{physical.Remove(e.KeyCode);keys.Remove(e.KeyCode);};
 Deactivate+=(o,e)=>{physical.Clear();keys.Clear();if(movie!=null){if(!Switching)PauseFilm(true);}else if(!Switching&&!Defeated&&scene>0&&scene<12)paused=true;};
 Listen();
#if !TEST
 StartClock();
#endif
 FormClosed+=(o,e)=>{
  tick.Stop();Application.Idle-=GameIdle;ReleaseFrame();
  if(coverPixels!=null)coverPixels.Dispose();coverArt.Dispose();DropPage();
  foreach(var im in smallPictures)if(im!=null)im.Dispose();
  CloseFilm();StopMusic();StopSound();
 };
}
// Use real presentation deadlines rather than sleeping in a coarse WM_TIMER.
// The quarter-speed impact only slows simulation time, not the render clock.
[DllImport("user32.dll")]static extern uint MsgWaitForMultipleObjectsEx(uint n,IntPtr handles,uint ms,uint mask,uint flags);
readonly Stopwatch frameWatch=new Stopwatch();
double lastFrame,due;
void StartClock(){
 frameWatch.Restart();
 tick.Interval=15;
 tick.Tick+=(o,e)=>FrameTick();
 tick.Start();Application.Idle+=GameIdle;
}
bool HiddenGame{get{return !Visible||IsDisposed||WindowState==FormWindowState.Minimized;}}
void FrameTick(){
 if(HiddenGame)return;
 double now=frameWatch.Elapsed.TotalSeconds;
 if(now<due)return;
 double step=paused?.05:1.0/60;
 if(now-due>step)due=now;
 due+=step;
 float elapsed=(float)(now-lastFrame);lastFrame=now;
 if(movie!=null&&movie.visible&&!Switching){
   if(!paused)FilmTick(elapsed);MusicTick();return;
 }
 float d=Math.Min(.085f,elapsed);
 while(d>0){float dt=Math.Min(.006f,d);UpdateGame(dt);d-=dt;}
 MusicTick();Invalidate();
}
void GameIdle(object sender,EventArgs e){
 if(HiddenGame||paused||movie!=null&&movie.visible&&!Switching)return;
 double remaining=due-frameWatch.Elapsed.TotalSeconds;
 if(remaining>0){
   uint delay=(uint)Math.Min(17,Math.Ceiling(remaining*1000));
   // No blocking when the player presses a key or the window needs a repaint.
   if(MsgWaitForMultipleObjectsEx(0,IntPtr.Zero,delay,0x04ff,4)!=258)return;
 }
 FrameTick();
}
[STAThread]static void Main(){
 SetProcessDPIAware();Application.EnableVisualStyles();
#if TEST
 try{using(var app=new Love())app.Test();}catch(Exception ex){Console.WriteLine(ex);Environment.ExitCode=1;}
#else
 timeBeginPeriod(1);try{Application.Run(new Love());}finally{timeEndPeriod(1);}
#endif
}
#if TEST
void Shot(string id,int w=1280){
 using(var bmp=new Bitmap(w,w*56/100)){using(var gr=Graphics.FromImage(bmp)){gr.ScaleTransform(w/1000f,w/1000f);PaintGame(gr);}bmp.Save("work/screen"+id+".png");}}

int clipFrame;
bool demo=Environment.GetEnvironmentVariable("OURHOME_DEMO")=="1";
void Clip(){
 if(!demo)return;
 using(var bmp=new Bitmap(1120,630)){
  using(var gr=Graphics.FromImage(bmp)){gr.Clear(ink);gr.TranslateTransform(0,1);gr.ScaleTransform(1.12f,1.12f);PaintGame(gr);}
  bmp.Save("preview/"+(clipFrame++).ToString("D4")+".jpg",System.Drawing.Imaging.ImageFormat.Jpeg);
 }
}
void ReadAll(){
 int budget=300;
 while(talk.Count>0&&budget-->0){reading=200;Use();}
 if(budget<=0)throw new Exception("Dialogue");}
void Require(bool flag,string what){if(!flag)throw new Exception(what);}
void RunPath(int n,bool hidden){
 Require(scene==n,"route start "+n);ReadAll();
 if(n==4)JumpAt(242,4125,6348,8065,9140);
 if(n==5)JumpAt(177,3095,3696,6026,9150);
 if(n==9)JumpAt(187,1330,4774,7455);
 if(n==4){JumpAt(1799,4775);if(!hidden)JumpAt(3330,3548);}
 if(n==5)JumpAt(1505,5160);
 if(n==9)JumpAt(2000,5460,7708);
 if(hidden){
 if(n==4)JumpAt(2455,2780,3210,3548);
 if(n==5){JumpAt(5225,5517);jumps.Remove(5760);}
 if(n==9)JumpAt(3540,3816);}
 int falls=0,hits=0;int mem=memories;int mobs=flock.Count;
 for(int j=0;j<16000&&scene==n;j++){
  if(Defeated){if(hurt<=0)Press(Keys.R);UpdateGame(.006f);continue;}
  ReadAll();keys.Add(Keys.D);
  if(!hidden&&n==5&&pursuitAge>0&&pursuitAge<5.31f&&j%5==0)Clip();
  if(n==4&&!hidden&&hurt>.352f&&hurt<.3581f)Shot("soloHurt");
  if(n==5&&!hidden&&pursuitAge>0){
   if(pursuitAge<.486f&&pursuitAge>=.48f)Shot("signal");
   if(pursuitAge>=3.8f&&pursuitAge<3.806f)Shot("pursuit");}
  if(n==9&&(help<2&&x>=Gate()-10||help==2&&x>=endX-20))Use();
  if(on!=null&&anim<=0&&jumps.Any(at=>x>=at&&x<at+5))Press(Keys.Space);
  int before=hp;float ox=x;UpdateGame(.006f);if(hp<before)hits++;
  if(x<ox-50&&scene==n){Console.WriteLine("fall "+ox+" => "+x);if(++falls>3)break;}}
 Console.WriteLine(n+" -> "+scene+" mobs "+mobs+" collected "+memories+" coins "+coins+" hits "+hits+" x="+x);
 Require(scene==(n==9?8:n+1)&&(!hidden||memories>mem),"Route "+n);}
void Dodge(){
 if(Skill==0&&Sweep()-x<172&&Sweep()>x&&y==433)Press(Keys.Space);
 if(Skill==3)for(int i=0;i<2;i++)if(Spike(i)-x<186&&Spike(i)>x&&y==433)Press(Keys.Space);
 if(Skill==1||Skill==2){int goal=Enumerable.Range(0,8).Where(i=>!Lane(i)).Select(i=>55+i*94).OrderBy(p=>Math.Abs(p-x)).First();if(Math.Abs(goal-x)>11)keys.Add(goal>x?Keys.D:Keys.A);}
 if(Skill==4)keys.Add(Keys.E);
 if(Skill==5&&clock<.89f)keys.Add(target>370?Keys.A:Keys.D);}
void Test(){
 if(Environment.GetEnvironmentVariable("HOME_CUT")=="1"){MeasureCut(1440);MeasureCut(1920);MeasureCut(2560);return;}
 if(demo)Directory.CreateDirectory("preview");
 if(Environment.GetEnvironmentVariable("HOME_FILM7")=="1"){MakeTrailer();return;}
 Require(scene==0&&coverArt.Width>1000,"menu");Require(ButtonAt(new PointF(851,351))==0&&ButtonAt(new PointF(850,423))==1&&ButtonAt(new PointF(120,80))==-1,"click");
 Press(Keys.Down);Require(menuChoice==1,"select");Press(Keys.Up);Press(Keys.Enter);
 Require(movie!=null&&ScoreScene==-1,"start plays movie, no BGM");
 for(int j=0;j<116;j++)UpdateGame(.006f);
 Press(Keys.Space);double pausedAt=movie.position;UpdateGame(.18f);
 Require(paused&&movie.position==pausedAt,"pause video");Press(Keys.Space);
 Require(movie.asset=="opening"&&movie.visible&&!movie.finale,"opening");
 for(int j=0;j<2100&&!Switching;j++)UpdateGame(.01f);
 Require(Switching&&movie.finished&&destination==1,"opening to apartment");
 Console.WriteLine("Opening: pause/resume, end and skip");
 for(int j=0;j<245;j++)UpdateGame(.006f);
 Require(movie==null&&scene==1,"end to apartment");
 skipCuts=true;Enter(0);skipCuts=false;SelectMenu(0);Press(Keys.Escape);
 Require(Switching&&scene==0,"out phase");for(int i=0;i<110;i++)UpdateGame(.006f);Require(Switching&&scene==1&&talk.Count>0&&reading==0,"covered");for(int i=0;i<150;i++)UpdateGame(.006f);
 Require(!Switching&&scene==1,"reveal");
 Enter(4);for(int i=0;i<120;i++)UpdateGame(.006f);Shot("transition");for(int i=0;i<300;i++)UpdateGame(.006f);
 Require(!Switching&&scene==4,"transition 4");
  skipCuts=true;
 foreach(int n in new[]{0,1,2,3,4,5,6,7,9,8,10,11,12}){
  Enter(n);if(n==7||n==8)ReadAll();if(n==8){Use();hearts=Shield;Require(ScoreScene==-1,"Victory CG lead-in");}
  int to=n==12?0:n==9?8:n==8?10:n==7?9:n+1;
  skipCuts=false;
  if(n==7){wave=Waves-1;clock=Period-.002f;UpdateGame(.006f);}else Enter(to);
  using(var bmp=new Bitmap(700,392))using(var gr=Graphics.FromImage(bmp)){
   gr.ScaleTransform(.7f,.7f);for(int i=0;i<26&&Switching;i++){if(i==1||i==7||i==13||i==19)PaintGame(gr);UpdateGame(.095f);}}
  Require(!Switching&&scene==to,"Smooth transition: "+n);skipCuts=true;}
 Console.WriteLine("All 13 scene transitions OK");
 TestNewGame();
 Enter(0);
 var song=new HomeSong();var samples=new short[48000];int peak=0;for(int j=0;j<14;j++){song.Render(samples,j);song.Render(samples,j);int amp=samples.Max(q=>Math.Abs((int)q));Require(amp>40&&amp<32767,"BGM");peak=Math.Max(peak,amp);}song.Render(samples,-1);song.Render(samples,-1);Require(samples.All(v0=>v0==0),"music pause");Console.WriteLine("Audio transitions 14/14, peak "+peak); if(Environment.GetEnvironmentVariable("OURHOME_SAMPLER")=="1"){
  var mix=new HomeSong();var chunk=new short[48000];var data=new List<short>();
  foreach(int cue in new[]{7,8,10,11,12})for(int i=0;i<12;i++){mix.Render(chunk,cue);data.AddRange(chunk);}
  mix.Render(chunk,-1);data.AddRange(chunk);
  using(var w=new BinaryWriter(File.Create("work/preview.wav"))){
   w.Write(0x46464952);w.Write(36+data.Count*2);w.Write(0x45564157);w.Write(0x20746D66);
   w.Write(16);w.Write((short)1);w.Write((short)2);w.Write(24000);w.Write(96000);w.Write((short)4);w.Write((short)16);
   w.Write(0x61746164);w.Write(data.Count*2);foreach(short v1 in data)w.Write((short)(Math.Max(-32766,Math.Min(32766,v1*3))));}}
 Enter(0);Enter(4);ReadAll();Hit();Require(hp==3&&hurt>0,"damage");
 coins=24;Collect(new Prize(0,0,0));Require(hp==3,"no coin heal");Enter(5);Require(hp==3,"no scene heal");
 Enter(8);ReadAll();Use();x=410;Require(Gale,"first gust");
 for(int k=0;k<261;k++)UpdateGame(.006f);
 Require(hp==2&&WindLoose&&hurt>0,"unlinked wind damage");
 for(int k=0;k<6;k++)UpdateGame(.006f);Shot("hurt");
 for(int k=0;k<8;k++)UpdateGame(.006f);
 keys.Add(Keys.E);for(int k=0;k<66;k++)UpdateGame(.006f);Shot("grip");
 for(int k=0;k<266;k++)UpdateGame(.006f);
 Require(hp==2&&steady,"linked protection");
 inv=0;Hit();inv=0;Hit();Require(Defeated&&hp==0,"loss");
 for(int k=0;k<168;k++)UpdateGame(.006f);
 Shot("loss");Require(Defeated&&hp==0,"no auto healing");Press(Keys.Enter);Require(hp==4&&!Defeated,"retry");
 Enter(0);Enter(8);ReadAll();Use();keys.Add(Keys.A);
 for(int k=0;k<605;k++)UpdateGame(.006f);
 Require(hp<=3&&x>=90&&windGap>15,"both partners inside left edge of the screen");
 Enter(0);Enter(8);ReadAll();Use();keys.Add(Keys.E);
 for(int j=0;j<660;j++)UpdateGame(.006f);Require(hp==4,"hold E blocks whole wind");
 Console.WriteLine("Health persistence, no regeneration, retry and both wind outcomes OK");
 if(demo){
  Enter(0);Enter(4);ReadAll();keys.Add(Keys.D);
  for(int i=0;i<365;i++){if(i%5==0)Clip();UpdateGame(.006f);}
  Enter(0);
 }
 Enter(1);ReadAll();x=125;Use();ReadAll();Require(photo,"Photo");
 x=299;Use();Require(task==0&&talk.Count==0,"no lamp interaction");
 foreach(int p in new[]{543,774,630}){x=p;Use();ReadAll();}
 RunPath(4,true);RunPath(5,true);ReadAll();Use();ReadAll();Require(scene==7,"Boss Intro");
 for(int j=0;j<11000&&scene==7;j++){keys.Clear();if(Defeated)Press(Keys.R);else if(talk.Count>0)ReadAll();else Dodge();UpdateGame(.006f);}
 RunPath(9,true);Require(runMask==31&&memories==5,"Five items, got "+runMask);ReadAll();Use();
 Require(scene==8&&task==2,"Boss final");Press(Keys.J);Require(shot==0,"Cannot fire early");
 for(int j=0;j<7100;j++){keys.Clear();if(Defeated)Press(Keys.R);else if(talk.Count>0){ReadAll();Use();}else Dodge();UpdateGame(.006f);}
 Require(scene==8&&hearts==0&&waveTotal>9,"Cannot win just dodging");
 Console.WriteLine("Defensive-only waves "+waveTotal+" boss hits "+hearts);
 int shots=0;bool testshot=false;
 for(int j=0;j<16000&&scene==8;j++){
   if(movie!=null){Require(movie.finale&&movie.asset=="ending"&&shots==4&&ScoreScene==-1,"victory CG");break;}
   keys.Clear();if(Defeated){if(hurt<=0){shots=0;Press(Keys.R);}UpdateGame(.006f);continue;}if(talk.Count>0){Console.WriteLine("retry boss");ReadAll();Use();}
   if(Full&&!Gale){Require(shot<=0,"double");Press(Keys.J);shots++;Require(love==0&&shot>0,"cost");}
   if(shots==4&&shot>.227f&&shot<.231f)Shot("finalflight");
   if(hearts==Shield&&goodbye>.437f&&goodbye<.444f)Shot("last");
   if(recoil>.102f&&recoil<.108f&&hearts<Shield)Shot("phase"+hearts);
   if(shot>.28f&&shot<.29f&&!testshot){testshot=true;Shot("heart",1500);}
   if(shot<=0&&recoil<=0){
    var dest=prizes.Where(o=>!o.taken).OrderBy(o=>Math.Abs(o.x-x)).FirstOrDefault();
    if(dest!=null){
     if(Math.Abs(x-dest.x)>16)keys.Add(dest.x>x?Keys.D:Keys.A);
     if(y>=433&&Math.Abs(x-dest.x)<104&&dest.y<321)Press(Keys.Space);}
    if(Skill==4)keys.Add(Keys.E);
    if(Skill==0||Skill==3)Dodge();}
   UpdateGame(.006f);}
 Require(movie!=null,"ending not reached");int afterBattle=score;
 for(int j=0;j<2300&&movie!=null;j++)UpdateGame(.01f);
 Require(movie==null&&scene==10&&afterBattle==score&&talk.Count>0,"ending returns to dialogue");
 BeginFilm(true);Press(Keys.Escape);Require(movie==null&&scene==10,"skip finale");
 Console.WriteLine("Ending: both natural finish and skip resume rooftop dialogue");
 Console.WriteLine("shots "+shots+" => "+scene+" score "+score);
 Require(scene==10&&shots==4,"four shots");
 ReadAll();for(int i=0;i<600;i++)UpdateGame(.006f);ReadAll();Require(scene==11,"Notebook");x=622;Use();ReadAll();Require(scene==12,"End");
 sceneAge=3;Shot("end");TestPhotos();
 Require(Stars(4999)==1&&Stars(5000)==2&&Stars(8999)==2&&Stars(9000)==3,"Stars");
 foreach(int n in new[]{4,5,9}){Enter(0);Enter(n);RunPath(n,false);}
 for(int i=0;i<=11;i++){Enter(i);if(i!=2&&i!=3&&i!=1&&i!=10&&i!=11)ReadAll();
  sceneAge=time=2;reading=100;
  if(i==1){Use();reading=100;Press(Keys.Back);Require(back==1,"Rewind");Use();Require(back==0,"Return");Use();reading=100;for(int j=0;j<200;j++)UpdateGame(.006f);}
  if(i==8){Use();wave=2;clock=1.58f;target=423;MoreGold();}
  if(i==4||i==9){keys.Add(Keys.D);for(int j=0;j<57;j++)UpdateGame(.006f);}
  Shot(i.ToString());if(i==9){for(int j=0;j<68;j++)UpdateGame(.006f);Shot("couple",1600);}}
 runMask=31;memories=5;Enter(11);ReadAll();x=636;Use();for(int k=0;k<236;k++)UpdateGame(.006f);Shot("book");Enter(2);while(!editing&&talk.Count>0){reading=100;Use();}reading=100;sceneAge=2;Shot("choose");Press(Keys.D2);Require(!editing&&!slowLine,"alt choice");
 if(demo){
  Enter(0);Enter(8);ReadAll();Use();x=460;
  for(int i=0;i<765;i++){
   if(i>321)keys.Add(Keys.E);
   if(i%5==0)Clip();UpdateGame(.006f);
  }
  Console.WriteLine("Preview frames: "+clipFrame);
 }
 Enter(1);time=2;using(var sheet=new Bitmap(1512,930)){
  using(var gr=Graphics.FromImage(sheet)){g=gr;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;gr.Clear(blushPaper);
  for(int j=0;j<2;j++)for(int p=0;p<6;p++){var st=g.Save();g.TranslateTransform(117+248*p,430+j*452);g.ScaleTransform(3,3);
   scene=4;Actor(j==0?"m":"f",0,0,1,p==0?0:1,p*1.27f,p>4?1:0,-160,0,-999,0);g.Restore(st);}}
  sheet.Save("work/poses.png");}
 if(Environment.GetEnvironmentVariable("OURHOME_SAMPLER")=="1"){
  using(var grid=new Bitmap(1600,1152)){
   using(var gr=Graphics.FromImage(grid)){
    g=gr;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;gr.Clear(blushPaper);
    for(int i=0;i<24;i++){
     var st=g.Save();int col=i%4,row=i/4;
     g.SetClip(new Rectangle(col*400,row*192,400,192));
     g.TranslateTransform(200+400*col,170+row*192);g.ScaleTransform(5,5);
     Stroke(-39,.65f,39,.65f,.25f,sepia);
     Actor("f",0,0,1,1,i*.31415927f,i<20?0:1,(i-21.5f)*350,0,-999,0);
     g.Restore(st);
    }
   }
   grid.Save("work/steps.png");
  }
 }
 foreach(int s in new[]{1,4,7,8,9}){Enter(s);while(talk.Count>0)Use();if(s==8)Use();using(var bmp=new Bitmap(1600,896))using(var gr=Graphics.FromImage(bmp)){
 gr.ScaleTransform(1.6f,1.6f);PaintGame(gr);var watch=Stopwatch.StartNew();for(int j=0;j<18;j++){time+=.016f;PaintGame(gr);}Console.WriteLine("scene "+s+" frame "+watch.Elapsed.TotalMilliseconds/18+"ms");}}
}
#endif
}
