using System;
using System.Drawing;
using System.Windows.Forms;
partial class Love{
 float focus,focusPos=500;
 void FocusTick(float dt){
  bool watch=talk.Count>0&&(scene==1||scene==6||scene==11||scene==10);
  float goal=scene==6?432:scene==10?500:scene==11?580:x<205?190:task==0?561:667;
  focusPos=Mix(focusPos,goal,Math.Min(1,dt*3.9f));
  focus=Approach(focus,watch?.17f:0,dt*.17f);}
 void Insert(){
  var state=g.Save();
  if(scene==11&&!CompleteBook&&task>0&&talk.Count>=10)LateInsert();
  else if(scene==11&&CompleteBook&&task>0&&(task==1||talk.Count>7)){
   float u=Smooth((time-bookStart)*1.7f);g.TranslateTransform(279,198+145*(1-u));g.RotateTransform(-2.6f);g.ScaleTransform(.6f+.4f*u,.6f+.4f*u);
   Scrap(-201,-98,406,237,BGC(0x385264));Scrap(-191,-91,388,222,blushPaper);Tape(131,-90,5,1);
   for(int i=0;i<8;i++){Dot(-175,-72+i*26,4,4,sepia);Stroke(-209,-73+i*26,-175,-73+i*26,4,BGC(0xcd975e));}
   Txt("我们家的开支本",19,-72,22,sepia,true,true);HeartSymbol(133,-56,8,rose,rose);
   for(int i=0;i<4;i++)Stroke(-148,-3+i*34,161,-3+i*34,1,BGC(0xb48169,123));
   Txt("住房贷款", -131,-30,18,ink,false,true);Txt("6,280 元",62,-30,18,ink,false,true);
   Txt("水电费   ·   菜钱   ·   车费",-131,6,18,ink,false,true);
   Txt("星期日，一起对账。",-131,40,18,ink,false,true);
   if(task==2){Txt(homePlan==0?"两碗热面，加一个蛋":"夜班结束，坐车回家",-131,74,19,redInk,false,true);HeartSymbol(119,85,9,rose,rose);}
   else Stroke(-126,92,-52,92,2,rose);
  }else if(scene==1&&Near(125)&&photo&&talk.Count>0){
   g.TranslateTransform(538,208);g.RotateTransform(-8);
   Scrap(-172,-63,344,126,blushPaper);
   Txt("结婚纪念日   ·   公交车票",0,-46,19,sepia,true,true);
   Stroke(-150,-7,150,-7,1,rose);Txt("民政局    →    新家",0,4,25,redInk,true,true);
   Tape(-128,-61,-14);HeartSymbol(123,28,13,rose,rose);}
  g.Restore(state);}
 float bookStart;
}
