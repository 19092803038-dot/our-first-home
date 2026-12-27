using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Love{
 Color rose=BGC(0xca5960),sepia=BGC(0x603949),blushPaper=BGC(0xffedd5),redInk=BGC(0xaa4046);
 void Scrap(float px,float py,float w,float h,Color color,bool stitches=false){
   using(var shape=new GraphicsPath()){
    shape.AddBezier(px+10,py,px+w*.25f,py+1,px+w*.84f,py-1.5f,px+w-10,py);
    shape.AddBezier(px+w-10,py,px+w+1,py,px+w-1,py+6,px+w,py+13);
    shape.AddLine(px+w,py+13,px+w-1,py+h-8);shape.AddBezier(px+w-1,py+h-8,px+w-1,py+h-2,px+w-4,py+h,px+w-10,py+h);
    shape.AddBezier(px+w-10,py+h,px+w*.52f,py+h+1,px+w*.34f,py+h-1,px+8,py+h);
    shape.AddBezier(px+8,py+h,px+2,py+h,px,py+h-2,px,py+h-7);
    shape.AddLine(px,py+h-7,px,py+10);shape.AddBezier(px,py+10,px,py+4,px+4,py,px+10,py);
    shape.CloseFigure();var state=g.Save();g.TranslateTransform(1,3);
    using(var sb=new SolidBrush(BGC(0x3b2039,87)))g.FillPath(sb,shape);
    g.Restore(state);using(var br=new SolidBrush(color))g.FillPath(br,shape);
    using(var pn=new Pen(BGC(0x653642,206),1.2f))g.DrawPath(pn,shape);
    if(stitches)using(var p=new Pen(Color.FromArgb(150,cream),1.05f)){p.DashPattern=new float[]{4,4};
      g.DrawLine(p,px+9,py+4,px+w-9,py+4);g.DrawLine(p,px+9,py+h-4,px+w-9,py+h-4);}}
 }
 void Tape(float p,float h,float r,int n=0){
  var st=g.Save();g.TranslateTransform(p,h);g.RotateTransform(r);
  Poly(BGC(n==0?0xd98778:0xd7a261,189),-23,-7,22,-7,20,-4,22,0,20,3,21,7,-22,7,-20,3,-23,0,-21,-4);
  for(int j=-18;j<=14;j+=7)Stroke(j,5,j+5,-5,.85f,BGC(0xffefce,147));g.Restore(st);}
 void Crest(float px,float py,float size){
  var st=g.Save();g.TranslateTransform(px,py);g.ScaleTransform(size/23,size/23);
  Dot(0,2,23,23,BGC(0x7a383e));Dot(0,0,23,23,rose);BGO(0,0,19,0xffdcc0,186,1.1f);
  Wash("-12 -2 l 0 -12 l 12 -2 l 10 -2 l 10 9 l -10 9 l -10 -2 z",0xffe1b9,0xffefce,1);
  HeartSymbol(0,1,5.8f,rose,rose);g.Restore(st);}
 void LifeStar(float p,float h,bool live,float loss){
   var st=g.Save();g.TranslateTransform(p,h);
   Medal(0,0,11.3f,false);
   if(live){
    var outline=BGC(0xac4051);
    for(int i=0;i<2;i++){
     float r=i==0?11.5f:9.1f;
     Poly(i==0?outline:rose,0,-r,.3f*r,-.32f*r,r,-.28f*r,.46f*r,.19f*r,.61f*r,.84f*r,0,.52f*r,-.61f*r,.84f*r,-.46f*r,.19f*r,-r,-.28f*r,-.3f*r,-.32f*r);}
    Stroke(-2,-3,0,-6,1.4f,cream);
   }
   if(loss>0){
    float a=1-loss;
    for(int i=0;i<2;i++){
     float side=i*2-1;var chunk=g.Save();
     g.TranslateTransform(side*a*15,-16*Sin(a*3.14159f)+a*24);g.RotateTransform(side*a*88);
     g.ScaleTransform(side,1);Wash("0 -11 l 3 -4 l 11 -3 l 5 2 l 7 10 l 0 6 l 2 1 l -1 -3 z",0xe4545b,0xb03c51,1,(int)(255*loss));
     g.Restore(chunk);
    }
    for(int k=0;k<6;k++){float b=k*1.0472f,r=7+a*23;Star(r*Sin(b),r*Sin(b+1.571f),2.7f*loss,gold);}
   }
   g.Restore(st);
 }
 void Status(){
  string name=new[]{"","新婚公寓","第一封信","还款日","账单街道","债务高塔","等等我","独自承担","同心一击","账单风暴","一张普通的账单","回家"}[scene];
  if(!CompleteBook&&(scene==10||scene==11))name=scene==10?"星期天的约定":"错过的早饭";
  float length=scene==10||scene==11&&!CompleteBook?240:182;
  Scrap(26,20,length,41,blushPaper);Crest(44,40,23);Txt("01",75,30,16,redInk);Stroke(102,31,102,52,1,BGC(0xb78571));
  Txt(name,109,28,19,ink,false,true);
  if(!Run&&!Fight)return;
  Scrap(219,20,147,41,blushPaper);
  for(int i=0;i<4;i++){
   float loss=i==hp?Sat(hurt/.56f):0;
   LifeStar(239+23*i,40,i<hp,loss);}
  Txt(WindLoose?"松手":Duo?"牵手":"独行",320,30,15,sepia);
  if(scene!=8){
   float r=Sat(Run?x/endX:(wave+clock/Period)/Waves);
   Stroke(392,42,601,42,8,sepia);Stroke(392,42,601,42,5,blushPaper);Stroke(392,42,392+208*r,42,4,rose);
   for(int j=0;j<5;j++)Dot(392+52*j,42,2,2,j*.25f<=r?pink:sepia);
   HeartSymbol(392+208*r,40,8.7f,rose,cream);
  }else{
   Scrap(379,16,234,50,sepia,true);Txt("房贷怪",392,28,19,cream,false,true);
   for(int j=0;j<Shield;j++){
    float p=474+j*36;bool broken=Shield-hearts<=j;
    Card(p-13,33,27,15,broken?BGC(0x8f6773):BGC(0xdb6d5f),5);
    if(!broken)Stroke(p-10,36,p+10,36,1.5f,cream);else HeartSymbol(p,40,8,pink,cream);}
   if(task==2){
    Scrap(26,76,Full?280:246,39,Full?rose:sepia,true);
    for(int i=0;i<Need;i++){if(i<love)Coin(47+i*24,95,8.6f,false);else{Dot(47+i*24,95,8,8,BGC(0x86606b));BGO(47+i*24,95,8,0xffd6ae,157,1);}}
    if(Full)Txt("J   发射爱心！",163,83,18,cream);
    else Txt(hearts==Shield?"合力完成":"爱心  "+love+" / 5",165,84,16,cream);}}
  Scrap(632,20,344,41,blushPaper);Coin(655,40,10,false);Txt(coins.ToString(),673,29,16,sepia);Stroke(717,28,717,51,.85f,redInk);
  Txt(score.ToString("D5")+" 分",727,28,17,sepia);for(int i=0;i<3;i++){
   float p=865+i*36;Medal(p,40,13,false);if(Stars(score)>i){Medal(p,40,10.9f,true);Star(p-3,36,2.8f,cream);}}
  if(combo>=2){Scrap(817,72,160,33,sepia,true);Txt(combo+" 连拾    ×"+(combo>=10?3:combo>=5?2:1),897,77,15,gold,true);Rect(824,104,145*Sat(comboLeft/2.25f),2,gold);}
 }
 void TalkPanel(){
   string s=Current;bool m=s[0]=='男',f=s[0]=='女',n=s[0]=='叙'||s[0]=='心';
   bool decision=editing&&back==0;
   float dy=(decision?-22:0)+3*(1-voiceFade);var st=g.Save();g.TranslateTransform(0,dy);
   Scrap(55,397,892,136,BGC(0xffefd9,249));Tape(894,398,8,1);Tape(84,399,-16);
   for(int j=0;j<3;j++)Stroke(198,435+j*29,919,435+j*29,.7f,BGC(0xc89b86,92));
   Dot(119,458,54,54,rose);Dot(119,458,52,52,cream);
   if(f||m)Portrait(m);else if(n)Crest(119,457,40);else Monster(118,503,92,0,0);
   Scrap(196,383,116,38,rose,true);
   Txt(n?(s[0]=='心'?"心里话":"两人日记"):m?"他":f?"她":"房贷怪物",254,391,18,cream,true,true);
   int len=s.Length-1;int visible=Math.Min(len,(int)reading);int max=30;
   string words=s.Substring(1,visible);
   if(len<=max)Txt(words,198,445,21,ink);
   else {Txt(words.Substring(0,Math.Min(visible,max)),198,431,20,ink);if(visible>max)Txt(words.Substring(max),198,461,20,ink);}
   if(!decision){
    if(pages.Count>0)Txt(back==0?"退格  回看":"回看中    ·    退格往前，空格往后",198,503,13,sepia);
    Txt(visible<len?"空格  显示整句":"空格  继续",788,500,15,redInk);
    HeartSymbol(906,512+1.5f*Sin(time*5),7,rose,rose);}
   else {for(int i=0;i<2;i++){float p=192+i*346;Scrap(p,491,333,52,answer==i?rose:blushPaper,answer==i);Txt((i+1)+"   "+choices[i],p+166,505,17,answer==i?cream:sepia,true);}}
   g.Restore(st);}
 void HelpLine(){
  string msg="";
  if(scene==1)msg=new[]{"按 E 收拾早餐盘。也可以先去左边看看婚照。","走到她身边，按 E 聊一聊","靠近桌上的信，按 E 拆开"}[task];
  if(scene==1&&Near(125))msg=photo?"按 E  再看看婚照":"按 E  看看婚照背后的车票";
  if(scene==6||scene==8&&task==1)msg="按 E   握住她的手";
  if(scene==11&&task==0)msg=CompleteBook?"走到桌边，按 E 翻开两个人的开支本":"走到桌边，按 E 拿起他留下的纸条";
  if(Run)msg=scene==4?"跳起来踩中小怪，按住空格借力弹高":scene==5?"登上债务高塔，留意会俯冲的信封":"牵着手向右跑，一起跃过障碍";
  if(Fight&&task!=1)msg=new[]{"账单冲击    ·    纸张靠近时跳起","催款信雨    ·    离开红线","交叉轰炸    ·    寻找安全的空隙","利爪震地    ·    连续跃过两道冲击波","利息风暴    ·    按住 E 牵紧彼此","催款印章    ·    跑出红色区域"}[Skill];
  if(time<until)msg=note;
  if(scene==9&&help<2&&x>=Gate()-78&&anim==0)msg=help==0?"按 E   拉她过断桥":"按 E   抓住她的手";
  if(scene==9&&help==2&&x>=endX-85)msg=CompleteBook?"按 E   一起冲破风暴":"本局还差 "+(5-memories)+" 件回忆。E 继续走向遗憾结局，或暂停按 B 补收。";
  if(scene==8&&task==2){
   if(shot>0)msg="爱心飞向房贷怪！";
   if(recoil>0)msg=hearts==Shield?"我们做到了":"爱心命中！还需要 "+(Shield-hearts)+" 次";}
  if(scene==8&&task==2&&Skill==4&&clock>=3.65f&&shot<=0&&recoil<=0)msg=Full?"风停了！按 J 发射爱心！":"风停了，趁现在捡金币！";
  if(Gale)msg=steady?"牵紧了！保持按住 E，等风停下。":"狂风来袭！按住 E 牵手，松开会被吹散并扣血。";
  if(Run){
   // Keep the whole lower play field free, including drop shafts below the current platform.
   bool gate=scene==9&&(help<2&&x>=Gate()-78&&anim==0||help==2&&x>=endX-85);
   bool special=scene==9&&(rescueGrace>0||rescueFlight>0||panicTime>0||hugTime>0||alarmIndex>=0&&alarmClock<.93f);
   if(scene==9&&!gate&&(special||time>=until)){TeamHud();return;}
   bool controls=time>=until&&!gate;
   if(controls&&t>7.5f)return;
   if(controls)msg="A D   移动      空格   跳跃      E   互动      Esc   暂停";
   if(scene==9&&gate&&!CompleteBook&&help==2)msg="还差 "+(5-memories)+" 件  ·  E 进入遗憾结局    Esc 后按 B 补收";
   if(anim>0&&task==1)return;
   float width=Math.Min(578,Math.Max(239,58+msg.Length*15.4f));
   if(controls)width=405;
   Scrap(26,73,width,34,BGC(0x432d45,224),true);
   HeartSymbol(45,90,6.7f,pink,cream);Txt(msg,60,79,msg.Length>33?14:15,controls||gate?gold:cream);
   return;
  }
  TeamHud();
  if(msg=="")return;
  if(Fight){
    // Fixed arena floor y=433. Place one line in the unused masonry below it.
    if(Gale)return;
    string tip=scene==8&&task==2&&Full&&shot<=0&&recoil<=0?"   ·   J  发射爱心":"";
    if(msg.Contains("发射爱心"))tip="";
    Scrap(208,496,584,36,BGC(0x3f2a42,208),true);
    Txt(msg+tip,500,502,16,cream,true);return;
  }
  Scrap(163,464,674,72,BGC(0x513348,232),true);HeartSymbol(192,489,7,pink,cream);HeartSymbol(808,489,7,pink,cream);
  Txt(msg,500,473,msg.Length>29?16:18,cream,true);
  Txt(scene==8&&task==2?"牵手收集 5 枚金币       J  发射爱心       命中 "+hearts+" / 4":"A D  或  ← →   移动       空格   跳跃       E   互动       Esc   暂停",500,505,14,gold,true);}
}
