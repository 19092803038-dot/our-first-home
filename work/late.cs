using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Love {
 void FinishFight(){
  if(CompleteBook)BeginFilm(true);
  else Enter(10);
 }
 void LateStory(int n){
  if(n==10){
   x=561;
   Say(()=>{task=1;t=0;},
    "叙最后一片瓦落在脚边。他的手机震了两下。",
    "男银行发来的。这一期扣款成功了。",
    "女嗯。手给我，刚才抓得太紧了。",
    "叙她把他的手翻过来。掌心里，四道浅浅的指甲印。",
    "女你手机上，还有一条消息。",
    "男主管排的班。我本来想等回家再跟你说。",
    "女四个晚班，你还是都接了？",
    "男下个月十五号，也得交。",
    "女……那星期天呢？",
    "男星期天早上我就回来。我们去巷口吃面。",
    "女好。别又一个人把两碗的钱都付了。",
    "叙她松开手，让他回消息。");
  }else{
   x=466;task=0;
   Say(null,"叙星期日，早上六点四十。",
    "叙她拎着两碗面上了楼。在门口腾出一只手，轻轻敲了两下。",
    "叙等了一会儿，她才想起来，自己带着钥匙。",
    "女我回来啦。",
    "叙桌上压着一张纸。她放下还烫手的袋子。");
  }
 }
 void LateNote(){
  task=1;
  Say(()=>Enter(12),
   "男「临时替人顶半天班。面你先吃，不用等我。」",
   "叙纸背是他算过的账。每个数字，她现在都能背下来。",
   "叙手机响了。她把筷子放下，按下接听。",
   "男吃了没？",
   "女刚吃。你呢？",
   "男也吃了。",
   "叙听筒那边，便利店的门响了一声。店员问他，饭团要不要热。",
   "女……要热。你跟他说，要热的。",
   "叙他笑了一下。有人在叫他的名字。",
   "男那我先……",
   "女嗯。去吧。",
   "叙她没告诉他，自己的那碗也还没动。",
   "叙早上七点十七分。她把两只碗，先后放进了冰箱。");
 }
 void LateTable(){
   Rect(-40,-25,1080,625,BGC(0x354159,93));
   for(int j=0;j<2;j++){
    float p=653+j*31;
    Dot(p,344,14,3,sepia);var sv=g.Save();g.TranslateTransform(p,342);
    Wash("-15 -10 c -14 -4 -10 2 -6 2 l 6 2 c 11 1 15 -6 15 -10 z",j==0?0xe8cdb5:0x97bbc2,0x573344,1.1f);
    Dot(0,-10,15,3,cream);Dot(0,-10,12.5f,2.2f,BGC(0xa55438));Dot(-3,-10,5,1.6f,gold);Dot(3,-10,2,1,BGC(0x63927b));
    Stroke(7,-10,19,-23,1.3f,sepia);Stroke(5,-10,13,-24,1.3f,sepia);
    if(task==0||talk.Count>3)for(int k=0;k<2;k++){
     float a=time*2+j*2+k*4;
     using(var pn=new Pen(BGC(0xfff2e6,118),1.6f))g.DrawBezier(pn,-6+8*k,-14,-19+8*k+5*Sin(a),-22,2+9*k,-27,-8+9*k+7*Sin(a),-36);
    }
    g.Restore(sv);
   }
   var sheet=g.Save();g.TranslateTransform(605,338);g.RotateTransform(-7);
   Poly(cream,-23,-5,15,-5,23,5,-17,5);Stroke(-16,-1,8,-1,1,sepia);Stroke(-12,2,2,2,1,rose);g.Restore(sheet);
   Shadow(x,433,26);Actor("f",x,433,dir,run,stride,air,v,squash,-999,0);
   if(task==0&&talk.Count==0){Dot(605,281,16,16,sepia);Txt("E",605,269,16,gold,true);}
 }
 void LateInsert(){
   float u=Smooth((time-bookStart)*1.58f);
   var st=g.Save();g.TranslateTransform(287,206+(1-u)*148);g.RotateTransform(-4+3*(1-u));g.ScaleTransform(.6f+.4f*u,.6f+.4f*u);
   Scrap(-177,-96,354,200,BGC(0xffe4b5));Tape(-96,-98,-11,1);
   for(int j=0;j<5;j++)Stroke(-157,-51+j*31,154,-51+j*31,1,BGC(0xb99884,155));
   Txt("星期日", -148,-80,17,redInk,false,true);
   Txt("临时替人顶半天班。",-145,-30,23,sepia,false,true);
   Txt("面你先吃，不用等我。",-145,2,23,sepia,false,true);
   Stroke(34,30,91,28,1.25f,redInk);Txt("早上五点二十",-1,43,16,sepia,false,true);
   g.Restore(st);
 }

 // Two places set for breakfast across an empty table.
 void ColdMorning(){
  Rect(-15,-15,1030,600,BGC(0x273351,104));
  float z=Smooth(sceneAge*.56f);
  var st=g.Save();g.TranslateTransform(0,(1-z)*8);
  for(int j=0;j<2;j++){
   var chair=g.Save();g.TranslateTransform(640+j*237,210+j*10);g.RotateTransform(j==0?-4:3);
   Card(-81,-39,162,188,BGC(0x3b2f42),28);Card(-78,-36,156,169,BGC(0x976657),27);
   Card(-68,-8,136,121,BGC(0x452838),16);Card(-62,-3,124,113,BGC(0x745254),14);
   for(int k=-2;k<=2;k++)Stroke(k*25,-4,k*25,108,8,BGC(0x976656));
   Stroke(-65,-31,64,-31,1.6f,BGC(0xffddb4,120));
   g.Restore(chair);
  }
  Rect(0,293,1000,267,BGC(0x693f43));Rect(0,296,1000,264,BGC(0xaf7863));
  for(int i=0;i<6;i++){
   float p=429+118*i;Stroke(p,296,p+93,560,2,BGC(0x6d4440,99));
   Stroke(p+2,296,p+97,560,2,BGC(0xffdab5,86));}
  for(int j=0;j<2;j++){
   float p=632+j*222,h=352+j*34;
   var bowl=g.Save();g.TranslateTransform(p,h);g.RotateTransform(j==0?-5:4);
   Dot(13,51,95,20,BGC(0x492b3a,107));
   Dot(0,52,41,10,sepia);Dot(0,49,40,10,cream);
   Wash("-84 0 c -82 63 74 77 84 0 z",j==0?0xf2d8bb:0xa9bfc2,0x5f3946,2.8f);
   Wash("-78 10 c -54 32 -28 51 45 34 c 14 56 -54 59 -78 10 z",0x503148,-1,0,68);
   Dot(0,0,86,31,sepia);Dot(0,-1,83,29,cream);Dot(0,2,76,23,BGC(0xa2573d));Dot(0,4,73,20,BGC(0xd58f50));
   for(int k=0;k<7;k++){var w=g.Save();g.TranslateTransform(-45+k*14,6*Sin(k*1.8f));g.RotateTransform(14*Sin(k*1.6f));
     Nib("-16 -5 c -3 -17 18 -4 5 0 c -16 4 -4 12 13 8",0xffdda1,2.7f);g.Restore(w);}
   Dot(21,2,24,13,BGC(0xffeed0));Dot(20,3,12,9,BGC(0xffaf4b));
   for(int k=0;k<14;k++)Dot(54*Sin(k*7),13*Sin(k*2.1f),3,1.8f,BGC(0x608260));
   for(int k=0;k<2;k++){
    Stroke(-87,10+k*7,97,-16+k*7,5.6f,sepia);
    Stroke(-87,9+k*7,97,-17+k*7,2,BGC(0xc08161));}
   g.Restore(bowl);
  }
  var paper=g.Save();g.TranslateTransform(696,497);g.RotateTransform(-6);
  Scrap(-118,-42,236,84,blushPaper);Tape(-76,-39,-7,1);
  Txt("面你先吃，不用等我。",0,-16,20,sepia,true,true);
  Nib("-4 15 c 32 14 54 15 87 11",0xc26460,1.3f);
  g.Restore(paper);
  Rect(0,0,1000,560,BGC(0x333056,54));g.Restore(st);
  Scrap(631,67,232,48,BGC(0x382c45,194),true);Txt("星期日   ·   07 : 17",747,78,19,cream,true);
 }
}
