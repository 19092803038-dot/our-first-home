using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Linq;
partial class Love {
const int Two=5000,Three=9000;
int Stars(int points){return points>=Three?3:points>=Two?2:1;}
void Medal(float px,float h,float r,bool lit){
 float[] f=new float[20];for(int i=0;i<10;i++){float a=i*.6283185f;float len=i%2==0?r:r*.48f;f[2*i]=px+Sin(a)*len;f[2*i+1]=h-(float)Math.Cos(a)*len;}
 if(lit)Glow(px,h,r*1.45f,gold);Poly(lit?gold:BGC(0x7d6570),f);if(lit&&r>12)Star(px-r*.28f,h-r*.2f,r*.19f,cream);}
void Title(){
 using(var shade=new LinearGradientBrush(new Rectangle(-1,0,1002,560),BGC(0x2a1f34,240),BGC(0x452d3d,0),0f)){shade.InterpolationColors=new ColorBlend{Colors=new Color[]{BGC(0x2a1f34,241),BGC(0x352339,190),BGC(0x452d3d,0),BGC(0x452d3d,0)},Positions=new float[]{0,.31f,.68f,1}};g.FillRectangle(shade,0,0,1000,560);}
 Scrap(52,48,463,462,BGC(0x432a3a,226),true);Tape(83,49,-12);Tape(480,506,-13);Txt("第 一 章   /   我 们 的 第 一 个 家",284,78,17,cream,true);
 for(int i=0;i<3;i++){float u=Smooth((sceneAge-.22f*i)/.5f);Medal(206+i*78,156,(i==1?39:31)*(.72f+.28f*u),Stars(score)>i&&u>.2);}
 Txt(score.ToString("N0")+"  分",284,207,35,gold,true);
 Txt("金币  "+coins+"    ·    最长连拾  "+topCombo+"    ·    回忆  "+memories+"/5",284,271,16,cream,true);
 Txt("无伤躲避  "+perfect+"  次       最高分  "+best,284,301,16,cream,true);
 string rate=score>=Three?"三星达成":score>=Two?"距三星还差 "+(Three-score)+" 分":"距二星还差 "+(Two-score)+" 分";
 Txt(rate,284,338,17,gold,true);
 Txt(CompleteBook?"结局  ·  明天，煮两碗":"遗憾结局  ·  错过的早饭",284,373,23,cream,true,true);
 Txt(CompleteBook?"房贷不会消失，但幸好，我们不是一个人。":"还缺「"+keepsakes[MissingId]+"」  ·  "+hiding[MissingId],284,409,14,pink,true);
 bool backtrack=!CompleteBook&&retrace!=null;
 Scrap(90,445,188,40,rose,true);Txt(backtrack?"B   回去补收":"回车   再走一次",184,454,16,cream,true);
 Scrap(293,445,179,40,sepia,true);Txt("H   返回首页",382,454,16,cream,true);
}
void LampAndCups(){
 Rect(241,361,97,10,BGC(0x763f34));Rect(246,370,87,61,BGC(0x8b5040));
 Rect(249,372,81,26,BGC(0xc38861));Rect(249,401,81,27,BGC(0xc38861));
 Dot(291,385,3,3,gold);Dot(291,413,3,3,gold);
 Stroke(253,361,326,361,2,BGC(0xf4cd91));
 Dot(292,358,19,4,ink);Stroke(292,324,292,355,4,ink);
 Poly(ink,270,333,279,304,305,304,315,333);
 Poly(BGC(0xc1987b),272,331,280,305,304,305,313,331);
 Dot(292,331,21,3,BGC(0x9b7158));
 for(int i=0;i<2;i++){
 float px=i==0?585:task==2?614:689;
 var st=g.Save();g.TranslateTransform(px,344);if(i==1)g.ScaleTransform(-1,1);
 BGO(9,-9,5,0x5a3935,255,3.7f);BGO(9,-9,5,0xe6b399,255,2);
 Card(-10,-18,20,19,ink,8);Card(-9,-17,18,17,i==0?BGC(0x70979f):BGC(0xcb7161),7);
 Dot(0,-16,9,2,cream);Dot(0,-15,8,1.3f,BGC(0x7c473d));
 Nib("-6 -13 l -6 -6",0xffefda,1,160);g.Restore(st);}
 if(task==0){Dot(636,342,25,4,ink);Dot(636,341,25,4,cream);Dot(636,339,14,3,Color.White);Dot(635,337,6,4,gold);}
 else Letter(task==2?661:636,331,40);
}
void Shadow(float p,float h,float rad){Dot(p,h,rad,5,BGC(0x291d31,80));Dot(p,h,rad*.68f,3,BGC(0x291d31,70));}
void Still(string id,float p,float h,int facing){Shadow(p,h,25);Actor(id,p,h,facing,0,0,0,0,0,-999,0);}
void Apartment(){
 if(scene==3){
  float u=Smooth(sceneAge/1.25f);Monster(733,433,40+342*u,7,u);
  for(int i=0;i<12;i++){float k=(i*.09f+sceneAge*.5f)%1;
   Bill(663+Sin(i*5+time*2)*184*k,345-k*298,12+13*k,i*44+time*120);}
  Still("f",240,433,1);Still("m",322,433,1);return;}
 Shadow(638,433,82);Rect(585,349,11,85,BGC(0x75483b));Rect(681,349,11,85,BGC(0x75483b));Card(570,345,137,14,BGC(0x673e39),5);Rect(572,345,133,6,BGC(0xd29a6b));
 if(scene==11&&!CompleteBook){LateTable();return;}
 if(scene==11){Bill(670,345,29,10,false);Rect(579,334,49,11,BGC(0x7b9d85));Rect(579,336,49,7,cream);Stroke(597,335,633,326,3,ink);
  if(task==2){Shadow(631,433,59);Actor("m",600,433,1,0,0,0,0,0,631,354);Actor("f",663,433,-1,0,0,0,0,0,631,354);}
  else {Still("f",733,433,-1);Player();if(talk.Count==0){Dot(611,289,15,15,sepia);Txt("E",611,277,16,gold,true);}}return;}
 LampAndCups();
 if(scene==2){Rect(0,0,1000,560,BGC(0x392435,174));var st=g.Save();g.TranslateTransform(500,206);g.RotateTransform(3*(1-Smooth(sceneAge)));Card(-192,-145,384,290,cream,8);
 Txt("住房贷款  ·  还款通知",0,-113,25,ink,true);Rect(-157,-62,314,2,BGC(0xd3a88d));Txt("本月应还金额",0,-39,17,ink,true);
 Txt("￥ 6,280.00",0,-2,37,ink,true);Txt("请于本月 15 日前还款",0,79,17,BGC(0xb74439),true);g.Restore(st);return;}

 Still("f",task==2?742:765,433,-1);Player();

 if(talk.Count==0){
  if(!photo)HeartSymbol(119,76+Sin(time*3)*3,11,rose,cream);float p=new float[]{543,765,659}[task],h=task==1?226:269+4*Sin(time*4);
  Dot(p,h,18,18,dark);Txt("E",p,h-13,17,gold,true);Poly(dark,p-6,h+15,p+6,h+15,p,h+23);}
}
void Player(){
 float gx=x,gy=y;
 if(Run){
  if(on==null){
   float z=100000;foreach(var l in floors)if(l.Covers(x)&&l.y>=y&&l.y<z)z=l.y;
   if(z-y<285)Shadow(x,z,(Duo?50:27)*(1-(z-y)/410));
  }else Shadow(x,on.y,Duo?51:27);
 }else if(scene!=10||CompleteBook)Shadow(x,433,Duo?51:28);

 if(scene==10){
  if(CompleteBook){
   float ay=gy-61+Sin(time*5)*.45f;
   Actor("f",gx-27,gy,1,0,0,0,0,0,gx,ay);Actor("m",gx+27,gy,-1,0,0,0,0,0,gx,ay);
   Glow(gx,ay,18,gold);Star(gx,ay,4,cream);
  }else{
   float gap=86+(task==1?Smooth(t/2.4f)*24:0);
   Still("f",gx-gap,gy,1);Still("m",gx+28,gy,task==1?1:-1);
  }
 }else if(!TeamActors())Actor("m",gx,gy,dir,run,stride,air,v,squash,-999,0);
 HurtFlare(gx,gy);
}
void Arena(){
 var st=g.Save();g.TranslateTransform(-camX,camY);
 if(Run){StreetItems();DrawMobs();DrawTeamHazards();}
 else{
  DrawLedge(new Ledge(-30,1070,433,"roof"));
  if(scene==10){
   float q=task==1?Smooth(t/2.1f):0;Rect(0,0,1000,560,CompleteBook?Color.FromArgb((int)(185*q),255,214,154):BGC(0x2b304f,70+(int)(q*91)));
   Bill(646,432,38,-7+Sin(time*1.7f)*1.4f,false);
   if(CompleteBook)for(int j=0;j<9;j++){
    float r=(time*.13f+j*.193f)%1;
    float px=170+j*88+48*Sin(r*4+j),py=98+320*r;
    Star(px,py,(1+Sin(2*time+j)*.5f)*2.4f,BGC(0xffe4bc,(int)(220*Sin(r*3.14159f))));
   }
  }
  else{
   int action=Fight&&talk.Count==0&&task!=1?new int[]{1,2,3,1,9,4}[Skill]:0;
   Monster(838,433,scene==6?277:334,recoil>0?8:action,recoil>0?1-recoil/.86f:Fight?clock/Period:0);}
  if(scene==6){
 float u=Sat((time-arrival)/1.36f),f=Mix(-55,369,Smooth(u));
 Shadow(f,433,26);Actor("f",f,433,1,Sin(u*3.14159f),f*.0455f,0,0,0,-999,0);
 Shadow(436,433,26);Actor("m",436,433,-1,0,0,0,0,1-u,-999,0);g.Restore(st);return;}
  if(scene==8&&(task==1||talk.Count>0))Still("f",85,433,1);if(scene==7){var sv=g.Save();g.TranslateTransform(66,333);g.ScaleTransform(.78f,.78f);Still("f",0,0,1);g.Restore(sv);Rect(0,332,106,10,ink);Rect(0,332,106,3,cream);Rect(0,342,97,90,BGC(0x443146));}
  if(Fight&&talk.Count==0&&task!=1&&shot<=0&&recoil<=0){PhaseDraw();Attack();}
 }
 foreach(var item in prizes)if(!item.taken&&item.x>camX-32&&item.x<camX+1040){
  if(item.kind>=10)FloatingMemory(item);else Coin(item.x,item.y,13,true);}
 Player();DrawArrow();
 foreach(var q in fx){if(LastActive&&q.label!=null)continue;var tint=Color.FromArgb((int)(255*Sat(q.ttl*3)),q.color);
  if(q.label==null)Star(q.x,q.y,3.5f*Sat(q.ttl*5),tint);
  else {Txt(q.label,q.x+1,q.y+2,15,Color.FromArgb(tint.A,ink),true);Txt(q.label,q.x,q.y,15,tint,true);}}
 g.Restore(st);
}
void PaintContent(Graphics gr){
 g=gr;g.InterpolationMode=InterpolationMode.Bilinear;g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
 if(movie!=null){DrawFilm();return;}
 if(scene==0){PaintMenu();Curtain();return;}
 var lens=g.Save();if(focus>.001f){g.TranslateTransform(-focusPos*focus,-390*focus);g.ScaleTransform(1+focus,1+focus);} FinalLens();Place(scene,camX);LivingScene();var st=g.Save();if(shake>0)g.TranslateTransform(shake*15*Sin(time*84),shake*23*Sin(time*97));
 if(scene==12){if(!CompleteBook)ColdMorning();Title();}
 else if(scene<=3||scene==11)Apartment();else Arena();
 g.Restore(st);
 g.Restore(lens);Insert();if(scene!=0&&scene!=12&&!LastActive){Status();MemoryHud();if(talk.Count>0)TalkPanel();else if(!Defeated)HelpLine();}
 if(dmg>0)Rect(0,0,1000,560,Color.FromArgb((int)(dmg*249),warn));
 if(Defeated)FailurePanel();
 Curtain();
 if(paused)PausePage();
}
void PausePage(){
 Rect(0,0,1000,560,BGC(0x251c2e,192));Scrap(163,35,674,493,BGC(0x472e43,248),true);Tape(211,36,-12);Tape(774,522,-12);
 Txt("歇一会儿",500,55,33,cream,true,true);
 Txt("本局回忆  "+memories+" / 5    ·    集齐五件，才能看到完整结局",500,114,16,gold,true);
 for(int j=0;j<5;j++){float p=266+117*j;bool a=(runMask&(1<<j))!=0;
  Dot(p,172,24,24,a?blushPaper:BGC(0x352537));Token(j,p,172,.92f);
  if(!a)Dot(p,172,23,23,BGC(0x372239,159));
  Txt(keepsakes[j],p,202,14,a?gold:pink,true);}
 Txt(CompleteBook?"回忆都在。我们一起回家吧。":"寻找「"+keepsakes[MissingId]+"」   ·   "+hiding[MissingId],500,238,16,cream,true);
 Stroke(205,272,795,272,1,BGC(0xd9a39b,140));
 Txt("双人     Tab 换人     他：G 挡伤     她：下落时按住空格滑翔",500,283,15,cream,true);
 Txt("E + 空格 默契跳     踩空按 E 互救     慌乱时站稳按 F 拥抱",500,310,15,cream,true);
 Txt("狂风时按住 E 牵手     攒 5 枚金币按 J 发射爱心，命中 4 次获胜",500,337,15,cream,true);
 Txt("通关一星      5,000 分二星      9,000 分三星      回忆每件 +500",500,372,15,gold,true);
 if(Run||Fight)Txt("R   从存档点继续"+(retrace!=null&&!CompleteBook?"     B   返回最早遗漏处（回退进度）":""),500,405,15,pink,true);
 Txt("M   音乐"+(musicOff?"关":"开")+"      N   音效"+(mute?"关":"开")+"      F11   全屏",500,440,15,cream,true);
 Txt("Esc   继续游戏       H   返回首页",500,474,19,gold,true);
}
}
