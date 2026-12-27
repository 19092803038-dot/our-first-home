using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Love{
 const int Need=5,Shield=4;
 int love,hearts,waveTotal,paid;
 float shot,recoil,shotX,shotY,goodbye,chargeStart;
 const float LastSpan=1.20f,LastFlight=.625f,Afterglow=.91f;
 bool LastActive{get{return scene==8&&task==2&&(hearts>=Shield||hearts==Shield-1&&shot>0);}}
 float LastCharge{get{return Sat((LastSpan-shot)/(LastSpan-LastFlight));}}
 float LastProgress{get{return Sat(1-shot/LastFlight);}}
 float BattleSlow{
  get{
   if(!LastActive)return 1;
   if(hearts>=Shield)return Mix(.25f,1,Smooth(goodbye/.4f));
   if(shot>LastFlight)return Mix(1,.56f,Smooth(LastCharge));
   float u=LastProgress;
   return Math.Max(.25f,.56f+.23f*Sin(u*3.14159f)-.31f*Smooth((u-.54f)/.46f));
  }
 }
 float FinalScale{
  get{
   if(!LastActive)return 1;
   float u=LastProgress;
   float zoom=.19f*Smooth(LastCharge)+.12f*Smooth((u-.33f)/.67f);
   if(hearts>=Shield)zoom=(.31f+.034f*Sin(Math.Min(1,goodbye/.16f)*3.14159f))*(1-Smooth((goodbye-.13f)/.70f));
   return 1+zoom;
  }
 }
 void FinalLens(){
  if(!LastActive)return;
  float scale=FinalScale;
  float focusX=Mix(Math.Max(106,Math.Min(702,shotX)),856,Smooth(LastProgress));
  float focusY=Mix(343,232,Smooth(LastProgress));
  g.TranslateTransform((1-scale)*focusX,(1-scale)*focusY);
  g.ScaleTransform(scale,scale);
 }
 bool Full{get{return love>=Need;}}
 void HeartStart(){
  hearts=love=paid=waveTotal=0;shot=recoil=goodbye=0;phaseRound=-1;phaseWarned=false;
 }
 void CupidsArrow(){
  if(scene!=8||task!=2||talk.Count>0||shot>0||hearts>=Shield||recoil>0)return;
  if(Gale){Hint("先按住 E 牵紧彼此，等风停下再发射！");return;}
  if(!Full){Hint("牵手再收集 "+(Need-love)+" 枚金币，就能发射爱心");until=time+1.25f;return;}
  love=0;shot=hearts==Shield-1?LastSpan:.65f;shotX=x;shotY=y-61;
  if(hearts==Shield-1){chargeStart=x;dir=1;pull=0;buffer=0;guardFlash=guardTime=glide=0;keys.Clear();}
  Sound(hearts==Shield-1?6:3);Burst(x,y-61,pink,15);
  inv=Math.Max(inv,1.3f);prizes.Clear();until=0;
 }
 void MoreGold(){
  if(Full||shot>0||recoil>0||hearts>=Shield)return;
  prizes.RemoveAll(p=>p.taken);
  if(prizes.Count>0)return;
  // A string of five coins bending over the arena, spanning the two safe lanes.
  bool reverse=(hearts%2!=0);
  float[] loc=hearts==0?new float[]{108,237,368,506,644}:hearts==1?new float[]{82,204,344,532,694}:hearts==2?new float[]{103,273,379,490,666}:new float[]{74,240,356,537,687};
  for(int j=0;j<5;j++){
   float k=reverse?loc[4-j]:loc[j];
   float h=(j+hearts)%3==1?267:378;if(hearts>=2&&j%2==0)h=hearts==3?248:282;
   if(Skill==1||Skill==2){int lane=(int)Math.Round((k-55)/94);if(Lane(lane))h=273;}
   prizes.Add(new Prize(k,h,2));
  }
 }
 bool Fly(float dt){
  if(hearts>=Shield){
   goodbye+=dt;recoil=Math.Max(.003f,recoil-dt);
   if(goodbye>=Afterglow)FinishFight();
   return true;}
  if(shot>0){
   float prev=shot;
   shot=Math.Max(0,shot-dt);
   if(hearts==Shield-1&&prev>LastFlight){
    shotX=x;shotY=y-61;
    if(shot<=LastFlight){Sound(3);Burst(x,y-100,cream,17);}
   }
   if(shot==0){
    hearts++;shake=hearts==Shield?.2f:.14f;recoil=.86f;Burst(794,272,pink,30);Burst(826,246,gold,16);Sound(4);
    Points(737,188,200,"同心");steady=false;pull=0;
    if(hearts==2)Hint("屋顶裂开了，还差两次！");
   }return true;}
  if(recoil>0){
   recoil=Math.Max(0,recoil-dt);
   if(recoil==0){clock=0;waveTotal++;wave=(wave+1)%Waves;wind=0;}
   return true;}
  return false;
 }
 // The ground sweeps and handhold check stay solo. On the other waves the
 // house sheds one early projectile, followed by a newly marked aftershock.
 int phaseRound=-1;
 float phaseMark;
 bool phaseWarned,phaseLatePaid,phaseEarlyPaid;
 bool ExtraWave{
  get{return scene==8&&task==2&&hearts>0&&hearts<Shield&&shot<=0&&recoil<=0&&
    !Defeated&&talk.Count==0&&(Skill==1||Skill==2||Skill==5);}
 }
 float PhaseHitAt{get{return Skill==5?3.58f:3.39f;}}
 float PhaseRadius{get{return hearts==1?32:hearts==2?47:55;}}
 float PhaseLateAt{get{return Skill==5?2.52f:2.48f;}}
 float PhaseSide(float mark){
  // Leave over 130 pixels on either side of the outer target.
  return mark<=394?mark+208:mark-208;
 }
 void PhaseTick(float dt){
  if(!ExtraWave||dt<=0)return;
  if(phaseRound!=waveTotal||clock<dt*1.4f){
   phaseRound=waveTotal;phaseWarned=phaseEarlyPaid=phaseLatePaid=false;
   phaseMark=target;
  }
  // Earliest extra attack lands before the standard rain or stamp.
  // It is tied to the original mark, so evading it also evades the stamp.
  bool early=clock>=.995f&&clock<1.135f;
  if(early&&!phaseEarlyPaid){
   phaseEarlyPaid=true;Burst(target,426,hearts==1?cream:gold,6);
  }
  if(clock>=PhaseLateAt&&!phaseWarned){
   phaseWarned=true;phaseMark=x;
  }
  bool late=hearts>=2&&phaseWarned&&clock>=PhaseHitAt&&clock<PhaseHitAt+.15f;
  if(late&&!phaseLatePaid){
   phaseLatePaid=true;Burst(phaseMark,422,pink,8);
   if(hearts>=3)Burst(PhaseSide(phaseMark),422,gold,6);
  }
  // Every added strike can be side-stepped or cleared with a normal jump.
  // No secondary hit is charged on a wave that already caused damage.
  if(damaged||pull>0||inv>0||hurt>0||(!early&&!late))return;
  float mark=early?target:phaseMark;
  bool overlap=Math.Abs(x-mark)<PhaseRadius;
  if(late&&hearts>=3)overlap|=Math.Abs(x-PhaseSide(mark))<PhaseRadius;
  if(overlap&&y>433-(hearts==1?33:hearts==2?46:55))Hit();
 }
 void PhaseDraw(){
  if(!ExtraWave)return;
  if(clock<=1.31f)PhaseStrike(target,clock,.995f,false);
  if(hearts>=2&&phaseWarned&&phaseRound==waveTotal&&clock>=PhaseLateAt){
   PhaseStrike(phaseMark,clock-PhaseLateAt,PhaseHitAt-PhaseLateAt,false);
   if(hearts>=3)PhaseStrike(PhaseSide(phaseMark),clock-PhaseLateAt,PhaseHitAt-PhaseLateAt,true);
  }
 }
 void PhaseStrike(float mark,float elapsed,float impact,bool mirror){
  float u=Sat(elapsed/impact),after=elapsed-impact,r=PhaseRadius;
  float appear=Smooth(elapsed/.15f),fall=Smooth((u-.55f)/.45f),end=1-Smooth((after-.14f)/.17f);
  if(end<=.001f||appear<.001f)return;
  int hot=hearts==1?0xffbb81:hearts==2?0xff6e45:0xff7993;
  int edge=0x622d41;
  int alpha=(int)(221*end*appear);
  if(after<0){
   // Keep warnings at foot level and above the projected impact point.
   BGR(mark-r,422,2*r,10,edge,alpha);
   BGR(mark-r+2,425,2*(r-2)*u,4,hot,alpha);
   for(int k=-1;k<=1;k+=2){
    float p=mark+r*k;
    BGL(p,412,p,431,2.2f,hot,alpha);
    BGL(p,412,p-k*7,418,1.75f,hot,alpha);
    for(int j=0;j<8;j++)BGE(p,396-j*24,1.24f,2.44f,hot,alpha/2);
   }
  }else{
   for(int j=0;j<5;j++){
    float px=mark+(j-2)*r*.4f,d=(hearts==1?28:hearts==2?42:51)-Math.Abs(j-2)*5;
    BGP(hot,alpha,px-r*.25f,432,px+4*Sin(j+time*13),432-d*end,px+r*.25f,432);
   }
   BGE(mark,430,r,5,0xffda94,alpha);
  }
  var st=g.Save();
  float px0=mark+(mirror?-1:1)*(1-fall)*Sin(7*u)*9,py=Mix(180+6*Sin(7*u),415,fall);
  g.TranslateTransform(px0,py);
  float size=appear*end*(.86f+u*.24f);g.ScaleTransform(size,size);
  MBGlow(0,0,42,145,BGC(hot));
  if(hearts==1){
   // One jagged piece of tile breaks off the cracked roof.
   g.RotateTransform(12*Sin(8*u));
   Wash("-17 -17 l -3 -27 l 17 -17 l 11 0 l 2 20 l -3 7 l -8 10 l -7 -5 z",0xa44751,edge,1.8f);
   Wash("-17 -17 l -3 -27 l 17 -17 l 12 -12 l -2 -20 l -13 -10 z",0xef9472,edge,1.5f);
   Nib("-4 -18 l 2 -8 l -2 -6 l 2 11",0xffdf96,1.6f);
  }else if(hearts==2){
   g.RotateTransform(8*Sin(12*u));
   Wash("-15 3 c -20 -10 -10 -18 -15 -33 c -6 -30 -4 -24 -2 -17 c 3 -33 11 -29 6 -50 c 20 -35 16 -22 14 -12 l 21 -21 c 19 -7 25 11 7 18 c -4 23 -13 14 -15 3 z",0xd84432,edge,1.8f);
   Wash("-7 8 c -13 -3 5 -8 2 -25 c 10 -16 16 9 6 13 c 0 16 -7 14 -7 8 z",0xffcf69,-1);
   Nib("-3 8 l 4 -3",0xfff5ba,3.7f);
  }else{
   // A loose escapement accelerates, then buries itself in the floor.
   g.RotateTransform((mirror?-1:1)*(180*u+302*fall));
   for(int k=0;k<10;k++){
    g.RotateTransform(36);
    Wash("-5 -17 l -4 -23 l 3 -23 l 5 -16 z",0xf08573,edge,1.17f);
   }
   BGE(0,0,18,18,edge);BGE(0,0,15.5f,15.5f,0xffce99);BGO(0,0,12.5f,0xb33349,243,2);
   Nib("-6 -3 l 0 0 l 5 -10",edge,2.65f);BGE(0,0,2.3f,2.3f,edge);
  }
  g.Restore(st);
 }
 void HeartSymbol(float px,float py,float size,Color fill,Color stroke){
  var st=g.Save();g.TranslateTransform(px,py);g.ScaleTransform(size/10,size/10);
  using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
   path.AddBezier(0,9,-2,7,-13,-1,-9,-6);
   path.AddBezier(-9,-6,-6,-10,-2,-8,0,-5);
   path.AddBezier(0,-5,4,-11,10,-8,10,-4);
   path.AddBezier(10,-4,10,1,5,5,0,9);path.CloseFigure();
   using(var b0=new SolidBrush(fill))g.FillPath(b0,path);
   using(var pn=new Pen(stroke,1.15f))g.DrawPath(pn,path);}
  Stroke(-6,-4,-4,-5,1.4f,Color.FromArgb(205,255,244,223));g.Restore(st);}
 // Converging sparks thread through the couple's hands. The last shot
 // follows a cubic arc and dilates time around the moment of contact.
 void FinaleHeart(float px,float py,float r,float u){
  var sv=g.Save();g.TranslateTransform(px,py);g.RotateTransform(-8+12*u);
  MBGlow(0,-6,r*2.4f,155,Color.LightSalmon);
  MBGlow(0,0,r*1.52f,195,Color.Gold);
  HeartSymbol(0,0,r, BGC(0xee5671),BGC(0xfff3bf));
  g.ScaleTransform(r/50,r/50);
  Wash("-39 -27 c -25 -52 -7 -29 -3 -19 c -5 -8 -10 -1 -19 4 c -27 10 -32 7 -39 4 c -45 -8 -45 -19 -39 -27 z",0xffaf99,-1,0,214);
  Wash("-26 13 c -4 27 25 -12 42 -22 c 47 -6 34 12 0 39 z",0xc43f63,-1,0,185);
  Nib("-36 -14 c -35 -28 -20 -32 -14 -26",0xfff6de,3.2f);
  Nib("12 -20 c 15 -30 29 -34 34 -27",0xffe9b8,2.3f);
  Star(-30,-27,8+2*Sin(time*16),Color.White);Star(20,2,4,cream);
  g.Restore(sv);
 }
 void LastPosition(float u,out float px,out float py){
  float q=Smooth(u)*.63f+.37f*u;
  px=Mix(shotX,858,q)+(1-q)*Math.Min(108,(858-shotX)*.43f);
  py=Mix(shotY-51,283,q)-85*Sin(3.14159f*q);
 }
 void DrawFinale(){
  g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
  if(hearts<Shield){
   float charge=Smooth(LastCharge),u=LastProgress,px,py;
   LastPosition(u,out px,out py);
   px=Mix(shotX,px,charge);py+=51*(1-charge);
   Rect(-12,-15,1024,590,BGC(0x351938,(int)(78*charge*(1-.55f*u))));
   // The keepsakes picked up this run spiral into the light between their hands.
   if(u<.13f){
    float arrival=Smooth(charge/.24f)*(1-Smooth((charge-.71f)/.29f));
    for(int k=0;k<5;k++){
     if((runMask&(1<<k))==0||arrival<.01f)continue;
     float a=(k-2)*.51f-.53f+.95f*charge;
     float radius=138*(1-Smooth((charge-.35f)/.65f));
     float tx=px+Sin(a)*radius,ty=py-Sin(a+1.571f)*radius;
     Glow(tx,ty,24*arrival,cream);Token(k,tx,ty,.84f*arrival);
    }
   }
   if(u<.26f){
    float baseAlpha=1-Smooth(u/.26f);
    for(int j=0;j<30;j++){
     float a=j*2.39996f+LastCharge*1.32f,t0=(j*.618f+LastCharge*1.9f)%1;
     float r=(24+(1-t0)*(79+j%4*15))*(1-.32f*charge);
     var c0=Color.FromArgb((int)(242*Sin(t0*3.14159f)*baseAlpha*charge),j%3==0?gold:cream);
     Star(px+r*Sin(a),py+r*Sin(a+1.5708f),1+j%4,c0);
    }
    for(int j=0;j<2;j++){
     float s=(LastCharge*2.15f+j*.5f)%1;
     BGO(px,py,25+85*s,0xffd28a,(int)(175*(1-s)*baseAlpha*charge),1.7f);
    }
   }
   if(u>0){
    for(int j=19;j>0;j--){
     float q=u-j*.019f;if(q<0)continue;
     float tx,ty;LastPosition(q,out tx,out ty);
     float r=1-j/20f;
     Dot(tx,ty,21*r,19*r,BGC(0xffb67d,(int)(100*r)));
     float v=Sin(q*16+j*.52f)*32;
     Star(tx,ty+v,6*r,Color.FromArgb((int)(242*r),cream));
     if(j%5==0)HeartSymbol(tx,ty-v,9*r,rose,cream);
    }
   }
   float size=9+39*charge+10*u+2*Sin(time*18);
   FinaleHeart(px,py,size,u);
   return;
  }
  float a1=Sat(goodbye/Afterglow),b1=1-(1-a1)*(1-a1),rise=Smooth(a1/.12f);
  float tail=1-Smooth((a1-.54f)/.46f);
  if(a1<.28f)Rect(-14,-12,1030,590,BGC(0xffedd1,(int)(162*(1-Smooth(a1/.28f)))));
  MBGlow(858,283,211+130*rise,(int)(230*tail),Color.LightGoldenrodYellow);
  if(a1<.19f)FinaleHeart(858,283,58*(1-Smooth(a1/.19f)),1);
  for(int j=0;j<3;j++){
   float s0=Sat(a1*1.62f-j*.11f);if(s0<=0||s0>=1)continue;
   BGO(858,283,13+(1-(1-s0)*(1-s0))*(300-j*43),j==1?0xf9a99b:0xfff5c5,(int)(203*(1-s0)),3.1f-j*.76f);
  }
  for(int j=0;j<45;j++){
   float a=j*2.4f,r=(107+(j*91)%316)*b1;
   float dx=Sin(a),dy=Sin(a+1.5708f);
   float px=858+r*dx,py=283+r*dy*.74f+108*a1*a1;
   if(px>1025||py>573||py< -18)continue;
   float life=tail*Smooth(a1/.14f);
   if(j%5==0&&life>.002f)HeartSymbol(px,py,life*(4+j%10),BGC(0xff7294),cream);
   else{
    float sz=(j%4+1)*1.53f;
    Stroke(px,py,px-dx*26*(1-b1),py-dy*20*(1-b1),1.5f,BGC(0xffecb5,(int)(191*life)));
    Star(px,py,sz*life,Color.FromArgb((int)(250*life),j%3==0?gold:cream));
   }
  }
  if(a1>.12f){
   float alpha=Smooth((a1-.12f)/.29f)*(1-Smooth((a1-.8f)/.2f));
   float cx=Mix(536,465,b1),cy=176-10*rise;
   Txt("这次，我们一起。",cx+2,cy+3,34,BGC(0x533342,(int)(230*alpha)),true,true);
   Txt("这次，我们一起。",cx,cy,34,BGC(0xffefd4,(int)(255*alpha)),true,true);
  }
 }
 void DrawArrow(){
  if(scene!=8||task!=2)return;
  if(LastActive){var state=g.Save();DrawFinale();g.Restore(state);return;}
  if(Full){for(int j=0;j<3;j++){float u=(time*.79f+j*.33f)%1;HeartSymbol(x+Sin(j*13+time*4)*14,y-67-u*65,4+4*(1-u),pink,cream);}}
  if(shot>0){
   float a0=1-shot/.65f;
   for(int j=9;j>=0;j--){float u=Sat(a0-j*.029f),sx=Mix(shotX,817,u),sy=Mix(shotY,248,u)-103*Sin(3.14f*u);
    if(j==0){Glow(sx,sy,54,pink);HeartSymbol(sx,sy,29+3*Sin(time*23),BGC(0xe75274),cream);Star(sx+19,sy-18,6,gold);}
    else{Dot(sx,sy,14-j,14-j,BGC(0xffb5b0,92));Star(sx+6,sy+Sin(j*24)*14,6-j*.37f,cream);}}}

 }
}
