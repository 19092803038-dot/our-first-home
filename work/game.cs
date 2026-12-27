using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;
using System.Linq;
partial class Love:Form{
static Stream Res(string id){return typeof(Love).Assembly.GetManifestResourceStream(id);}
Bitmap a=new Bitmap(Res("9"));
void Assets(){InitActors();InitMonster();}
string[] script=new StreamReader(Res("d")).ReadToEnd().Split(new char[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries).Select(s=>s.Substring(0,1)+s.Substring(4,s.Length-5)).ToArray();
Queue<string> talk=new Queue<string>();Action next;int scene,task,hp,dir=1,wave,help;float x,y,v,t,time,inv,chase,clock,anim,target;bool paused,mid,rescue;string note="";float until;
HashSet<Keys> keys=new HashSet<Keys>();
bool Run{get{return scene==4||scene==5||scene==9;}}
bool Fight{get{return scene==7||scene==8;}}
bool Duo{get{return scene>=8&&scene<=10;}}
void Say(Action done,params string[] lines){next=done;foreach(var s in lines)talk.Enqueue(s);back=0;reading=voiceFade=0;keys.Clear();speed=0;run=0;buffer=0;}
string[] Lines(int start,int length){return script.Skip(start).Take(length).ToArray();}
void Hint(string s){note=s;until=time+3;}
new void Enter(int n){StartTransition(n);}
void LoadScene(int n){
CloseFilm();
if(n==0||n==1)hp=4;
Setup(n);scene=n;MakeLevel();talk.Clear();x=145;y=Run?420:433;v=t=inv=clock=anim=0;wave=task=help=0;mid=rescue=false;chase=-400;dir=1;until=0;keys.Clear();
HeartStart();focus=0;focusPos=500;SceneText(n);NewMobs();ResetPursuit();TeamReset();LoadPoint();
}
void Use(){
 if(paused||Switching||Defeated||movie!=null)return;
 if(talk.Count>0){AdvanceText();return;}
 if(scene==0||scene==12){Enter(1);return;}
 if(scene==1)HomeAction();
 else if(scene==11&&Near(622)&&task==0){bookStart=time;Notebook();}
 else if(scene==6)Enter(7);
 else if(scene==8&&task==1){task=2;Hint("牵手捡满 5 枚金币，按 J 发射爱心");}
else if(scene==9&&anim<=0&&on!=null){
 if(help<2&&x>=Gate()-78){anim=1.25f;linkX=x;linkY=y;Hint(help==0?"握紧，我拉你上来！":"这回换我，抓住我的手！");Sound(3);}
 else if(help==2&&x>=endX-85){anim=2;task=1;Sound(3);}}
}
float Gate(){return bridges[help];}
bool Near(float p){return Math.Abs(p-x)<75;}
float arrival=-5;float speed,buffer,coyote,stride,run,air,squash,shake,linkX,linkY,comboLeft,sceneAge,dmg,wind,pull,pullFrom;
int score,coins,memories,combo,topCombo,best,baseScore,baseCoins,baseMem,baseCombo,perfect,basePerfect;
bool mute,damaged,steady,lampPending;
const float WalkSpeed=286;
float Sin(float u){return (float)Math.Sin(u);}
float Sat(float n){return Math.Max(0,Math.Min(1,n));}
float Mix(float l,float r,float f){return l+(r-l)*f;}
float Smooth(float n){float u=Sat(n);return u*u*(3-2*u);}
float Approach(float n,float dest,float d){return Math.Abs(dest-n)<=d?dest:n+Math.Sign(dest-n)*d;}
void Setup(int n){
 if(n==0||n==1){runMask=0;score=coins=memories=topCombo=perfect=0;}
 if(n!=scene||n<=1){baseScore=score;baseCoins=coins;baseMem=memories;baseCombo=topCombo;basePerfect=perfect;}
 else{score=baseScore;coins=baseCoins;memories=baseMem;topCombo=baseCombo;perfect=basePerfect;}
 if(n==12){best=Math.Max(score,best);SaveBest();}
 speed=buffer=coyote=stride=run=air=squash=shake=comboLeft=sceneAge=dmg=wind=pull=hurt=freeze=windGap=0;
 lampPending=damaged=steady=false;combo=0;
}
void Points(float p,float h,int add,string desc){
 score+=add;fx.Add(new Flash(p,h,1,0,-45,gold,desc+" +"+add));}
void Burst(float p,float h,Color col,int n=9){
 for(int i=0;i<n;i++)fx.Add(new Flash(p,h,.26f+(float)dice.NextDouble()*.32f,dice.Next(-92,93),dice.Next(-138,-18),col,null));}
void Collect(Prize o){
 o.taken=true;
 if(o.kind>=10){TakeMemory(o);return;}
 if(scene==8&&task==2&&o.kind==2){love=Math.Min(Need,love+1);if(Full)Sound(3);}coins++;combo++;comboLeft=2.25f;topCombo=Math.Max(combo,topCombo);
 int add=combo>=10?30:combo>=5?20:10;
 Points(o.x-32,Math.Min(y-143,o.y-50),add,"");Burst(o.x,o.y,gold,5);Sound(0);

}
void Respawn(){
 ResetMobs();foreach(var l in floors)l.timer=0;
 x=safeX;y=safeY;on=floors.Find(l=>l.Covers(x)&&l.baseY==safeY);
 if(on==null)on=floors[0];
 y=camBase=ledgeY=on.y;camX=Math.Max(0,x-295);camY=420-y;
 ResetPursuit();speed=v=run=buffer=air=0;inv=2;keys.Clear();dir=1;
 if(scene==9){rescueGrace=rescueFlight=glide=glideUsed=panicTime=guardTime=hugTime=0;alarmIndex=-1;lastSolid=null;}
}
void Hit(bool fall=false){
 if(Defeated||(!fall&&inv>0))return;
 if(TeamHit(fall))return;
 hp--;inv=1.45f;hurt=.56f;freeze=.066f;combo=0;comboLeft=0;shake=.32f;dmg=.29f;
 damaged=true;Sound(2);Burst(x,y-48,pink);
 if(Defeated){keys.Clear();speed=buffer=0;return;}
 if(fall){Respawn();SavePoint();}
}
int[] solo={0,1,5,2,3,0};
int[] both={4,2,5,3,4,0,1,5,2};
int Skill{get{return (scene==7?solo:both)[wave];}}
int Waves{get{return scene==7?solo.Length:both.Length;}}
float Period{get{return Skill==4?4.6f:Skill==5?4.25f:3.65f;}}
float Sweep(){return 806-(clock-1.12f)*(scene==7?464:535);}
float Rain(int i){return 433+(clock-2.05f-(i%4)*.104f)*608;}
bool Lane(int i){return (i+wave)%4>=2;}
float Spike(int j){return 768-(clock-1.06f-j*1.06f)*545;}
float StampY(float z){return z<1.37f?-3: z<=1.67f?433*Smooth((z-1.37f)/.3f):z<2.15f?433:433*(1-Smooth((z-2.15f)/.7f));}
void FightTick(float dt){
 if(scene==8&&Fly(dt))return; if(clock==0){
  target=x;damaged=steady=gustSound=false;wind=0;if(scene==7){prizes.Clear();
  if(Skill==1||Skill==2){for(int i=0;i<8;i++)if(!Lane(i))Row(55+i*94,373,1);}
  if(Skill==0||Skill==3)Row(Math.Min(700,x+20),259,1);
  if(Skill==5)Row(target>365?target-228:target+168,370,2);}
 }
 if(scene==8)MoreGold();float before=clock;clock+=dt*(Skill==4?1:scene==8?1.095f+hearts*.047f:1.055f+wave*.013f);
 PhaseTick(dt);
 if(Skill==0&&Math.Abs(Sweep()-x)<52&&y>383)Hit();
 if(Skill==1||Skill==2){for(int i=0;i<8;i++)if(Lane(i)&&Math.Abs(x-(55+i*94))<42&&Rain(i)>y-98&&Rain(i)<y+50)Hit();}
 if(Skill==3){
  for(int j=0;j<2;j++){if(before<1.06f+j*1.06f&&clock>=1.06f+j*1.06f){shake=.11f;Sound(4);}
   if(Math.Abs(Spike(j)-x)<38&&y>391)Hit();}}
 if(Skill==4)WindTick(dt);
 if(Skill==5){
  if(before<1.67f&&clock>=1.67f){Sound(4);shake=.16f;}
  if(scene==8&&!rescue&&clock>1.35f&&clock<1.66f&&Math.Abs(x-target)<120){rescue=true;pull=.35f;pullFrom=x;Hint("她拉住了你！");}
  if(clock>1.64f&&clock<2.26f&&Math.Abs(x-target)<118&&pull<=0)Hit();}
 if(Defeated||!Fight||talk.Count>0)return;
 if(clock>=Period){if(!damaged&&(scene==7||paid<8)){perfect++;paid++;Points(x,y-119,120,"无伤");Burst(x,y-72,gold);}
 clock=0;waveTotal++;if(scene==7){prizes.Clear();if(wave+1==Waves){clock=Period;Enter(9);}else wave++;}else wave=(wave+1)%Waves;}
}
void Motion(float dt){
 int move=(keys.Contains(Keys.Right)||keys.Contains(Keys.D)?1:0)-(keys.Contains(Keys.Left)||keys.Contains(Keys.A)?1:0);
 float top=scene==1||scene==11?204:WalkSpeed;
 if(steady)top=123;
 if(scene==8&&Gale&&clock>.16f&&GripKey)top=123;
 speed=Approach(speed,move*top,dt*(move==0?2850:2240));
 if(Math.Abs(speed)>8)dir=Math.Sign(speed);
 bool landed=Run?on!=null:y>=433;
 float old=x;
 float boundary=scene==8?75+windGap:scene==9?75:50;
 x=Math.Max(boundary,Math.Min(Fight?713:Run?endX:940,x+speed*dt));
 if(LastActive){
   float arrival=Smooth(LastCharge);
   x=Mix(chargeStart,Math.Max(chargeStart,302),arrival);speed=buffer=0;dir=1;
 }
 if(Run)x=Math.Max(limitX,x);
 if(scene==9&&help<2)x=Math.Min(x,Gate());
 if(pull>0){pull=Math.Max(0,pull-dt);x=Mix(pullFrom,target<375?target+180:target-180,Smooth(1-pull/.35f));}
 float advance=Math.Abs(x-old);stride+=advance*.04553f;
 run=Approach(run,Sat(advance/dt/top),dt*10);
 if(landed)coyote=.105f;else coyote-=dt;
 if(buffer>0&&coyote>0&&!steady){
   v=TeamJump();on=null;coyote=0;buffer=0;Sound(1);Burst(x,y,cream,3);}
 buffer-=dt;
 if(Run&&on!=null){
   if(!on.Covers(x))on=null;
   else{
    y=on.y;ledgeY=y;
    foreach(float at in pads)if(Math.Abs(x-at)<24){on=null;v=-887;coyote=0;Sound(3);Burst(x,y,teal,18);break;}
   }}
 if(Run&&on==null||!Run&&(v!=0||y<433)){
  float oy=y;v+=TeamGravity()*dt;y+=v*dt;
  if(v>0&&Run){
   foreach(var l in floors)if(l.Covers(x)&&oy<=l.y+2&&y>=l.y){on=l;y=l.y;ledgeY=y;break;}}
  if(on!=null||!Run&&y>=433){if(!Run)y=433;squash=Sat(v/625);v=0;if(squash>.52f)Burst(x,y,cream,4);}
 }
 squash=Approach(squash,0,dt*5.7f);air=Approach(air,Run?on==null?1:0:y<433?1:0,dt*10);
}
float ObjX(Hazard o){float z=t+o.delay;
 return o.x+(o.type=="clock"?Sin(z*2.7f)*86:o.type=="slide"?Sin(z*2)*81:o.type=="pend"?Sin(Sin(z*2.36f)*1.04f)*172:0);}
float ObjY(Hazard o){float z=t+o.delay;
 return o.y+(o.type=="stamp"?StampY(z%3.8f)-433:o.type=="pend"?172*((float)Math.Cos(Sin(z*2.36f)*1.04f)-1):0);}
void Route(float dt){
 foreach(var l in floors){
 if(l.type=="lift")l.y=l.baseY+Sin(t*2.25f)*37;
 if(l.type=="fragile"&&(on==l||l.timer>0))l.timer+=dt;}
 if(tipIndex<stops.Count&&x>=stops[tipIndex]){note=tips[tipIndex++];until=time+3.6f;}
 CheckMissed();RestPoint();if(talk.Count>0)return;MobTick(dt);if(Defeated)return;
 if(saveIndex<saves.Count&&x>=saves[saveIndex]){
  float p=saves[saveIndex++];var l=floors.First(k=>k.Covers(p)&&k.type=="roof");
  safeX=p;safeY=l.y;Burst(p,l.y-80,teal);Points(p,l.y-133,50,"存档点");lampAt=time;lampPending=true;}
 if(PursuitTick(dt)){Hit();return;}
 foreach(var o in dangers){
   float xx=ObjX(o),yy=ObjY(o);
   if(Math.Abs(x-xx)>(o.type=="stamp"?85:37))continue;
   if(y>yy-(o.type=="stamp"?142:47)&&y<yy+88)Hit();}
 if(Defeated)return;
 if(y>ledgeY+265){Hit(true);return;}
 if(x>=endX&&scene!=9&&on!=null){Enter(scene+1);return;}
}
void Camera(float dt){
 if(!Run)return;
 camX=Mix(camX,Math.Max(0,x-296),1-(float)Math.Exp(-dt*9));
 if(on!=null)camBase=on.y;
 float top=Math.Min(camBase,y+152);
 camY=Mix(camY,404-top,1-(float)Math.Exp(-dt*6.9));}
void UpdateGame(float dt){
 if(paused)return;
 if(Switching){TransitionTick(dt);return;}
 if(movie!=null){FilmTick(dt);return;}
 if(Fight)dt*=BattleSlow;
 if(freeze>0){freeze=Math.Max(0,freeze-dt);return;}
 hurt=Math.Max(0,hurt-dt);
 windGap=Approach(windGap,WindLoose?16:0,dt*106);
 if(Defeated){shake=Math.Max(0,shake-dt);dmg=Math.Max(0,dmg-dt);inv=0;return;}
 if(scene==0)for(int j=0;j<buttonLight.Length;j++)buttonLight[j]=Approach(buttonLight[j],(keyboardMenu?menuChoice:hover)==j?1:0,dt*8);
 time+=dt;FocusTick(dt);sceneAge+=dt;dmg=Math.Max(0,dmg-dt);shake=Math.Max(0,shake-dt);
 if(talk.Count>0){reading+=dt*22;voiceFade=Sat(voiceFade+dt*5);run=Approach(run,0,dt*7);speed=0;return;}
 t+=dt;
 if(scene==10&&task==1&&t>3.4f){Enter(11);return;}
 if(!(Run||Fight||scene==1||scene==11)||scene==8&&task==1)return;
 for(int i=fx.Count-1;i>=0;i--){var q=fx[i];q.x+=dt*q.dx;q.y+=dt*q.dy;if(q.label==null)q.dy+=dt*340;if((q.ttl-=dt)<=0)fx.RemoveAt(i);}
 inv-=dt;if((comboLeft-=dt)<0)combo=0;
 if(anim>0){
  anim-=dt;
  if(task==1){x+=dt*186;run=1;stride+=dt*10;}
  if(anim<=0){
   anim=0;if(task==1){Enter(8);return;}
   x=Gate()+310;limitX=x-33;help++;on=floors.Find(l=>l.Covers(x));y=ledgeY=on.y;safeX=x;safeY=y;speed=v=0;
   Points(x,y-118,220,"默契");lampAt=time;lampPending=true;}
 }else if(!TeamTick(dt)){
   Motion(dt);
   if(Run)Route(dt);else if(Fight)FightTick(dt);if(Switching||Defeated)return;}
 Camera(dt);
 if((Run||Fight)&&talk.Count==0&&!WindLoose){
  foreach(var o in prizes)if(!o.taken&&(Math.Abs(o.x-x)<(Duo?59:33)&&Math.Abs(o.y-y+53)<68||scene==9&&anim>0&&task==0&&o.x>linkX&&o.x<Gate()+310&&o.x< linkX+(1-anim/1.25f)*410))
   Collect(o);}
 if(lampPending){lampPending=false;SavePoint();}
}
void Press(Keys k){
 if(k==Keys.F11){bool full=FormBorderStyle==FormBorderStyle.None;WindowState=FormWindowState.Normal;FormBorderStyle=full?FormBorderStyle.Sizable:FormBorderStyle.None;if(!full)WindowState=FormWindowState.Maximized;return;}
 if(k==Keys.M){musicOff=!musicOff;return;}if(k==Keys.N){mute=!mute;return;}
 if(Switching)return;
 if(movie!=null){
  if(k==Keys.Escape)EndFilm();
  else if(k==Keys.Space||k==Keys.Enter)PauseFilm(!paused);
  return;}
 if(Defeated){
  if(k==Keys.H)Enter(0);
  if(k==Keys.R||k==Keys.Enter)RetryAfterLoss();
  return;
 }
 if(scene==0&&gallery){MenuKeys(k);return;}
 if(scene==12){
  if(k==Keys.Escape||k==Keys.H)Enter(0);
  else if(k==Keys.B)GoBackForMemory();
  else if(k==Keys.E||k==Keys.Space||k==Keys.Enter){if(!CompleteBook&&retrace!=null)GoBackForMemory();else Use();}
  return;}
 if(k==Keys.Escape&&scene==0){keyboardMenu=true;menuChoice=1;return;}
 if(k==Keys.Escape){paused=!paused;keys.Clear();keys.Add(k);return;}
 if(paused){if(k==Keys.B&&(Run||Fight)&&retrace!=null){GoBackForMemory();return;}
 if(k==Keys.R&&(Run||Fight)&&HasSave){savedPoint.health=Math.Min(savedPoint.health,hp);ResumeGame();return;}if(k==Keys.H){paused=false;Enter(0);}return;}
 if(MenuKeys(k))return;
 if(talk.Count>0){
  if(k==Keys.Back&&pages.Count>back){back++;reading=100;return;}
  if(editing&&back==0){
   if(k==Keys.Left||k==Keys.A||k==Keys.Right||k==Keys.D){answer=1-answer;reading=100;return;}
   if(k==Keys.D1||k==Keys.D2){answer=k==Keys.D1?0:1;reading=100;Use();return;}}
  if(k==Keys.E||k==Keys.Enter||k==Keys.Space)Use();
  return;}
 if(LastActive||TeamPress(k))return;
 if(k==Keys.J){CupidsArrow();return;}
 if(k==Keys.E||k==Keys.Enter)Use();
 else if((k==Keys.Space||k==Keys.W||k==Keys.Up)&&talk.Count==0&&anim<=0)buffer=.16f;
}
}
