using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
partial class Love {
 readonly string[] keepsakes={"晚饭便签","家门钥匙","公交票","电影票","婚戒"};
 readonly string[] photoTitles={"加班留下的晚饭","第一次拥有共同的家","领证那天坐错车","第一次约会","结婚时许下的承诺"};
 readonly string[] hiding={"街口的红账单后","街道路灯后的上层纸台","高塔印章上方的窄台","双人路段的钟摆上方","第二座断桥后的高处"};
 int runMask,albumMask,toastId;
 float foundAt=-10,lampAt=-10;
 bool CompleteBook{get{return runMask==31;}}
 int MissingId{get{for(int i=0;i<5;i++)if((runMask&(1<<i))==0)return i;return -1;}}
 void TakeMemory(Prize o){
   int id=o.kind-10,bit=1<<id;
   if((runMask&bit)!=0)return;
   runMask|=bit;memories++;
   albumMask|=bit;WriteAlbum();foundAt=time;toastId=id;
   Burst(o.x,o.y,pink,20);Points(o.x-12,o.y-68,500,"回忆");Sound(3);
   Hint(CompleteBook?"五件回忆都在。我们一起回家吧。":"已收入相册  ·  "+photoTitles[id]+"     "+memories+" / 5");
   if(retrace!=null&&MissingId!=retrace.missing)retrace=null;
   SavePoint();
 }
 // One drawing per memento; the same silhouettes label the locked album pages.
 void Token(int id,float px,float py,float scale){
  var st=g.Save();g.TranslateTransform(px,py);g.ScaleTransform(scale,scale);
  var rim=BGC(0x653944);var sun=BGC(0xffbf4e);var gleam=BGC(0xfff3b3);
  if(id==0){
    g.RotateTransform(-9);
    Wash("-15 -16 l 15 -16 l 15 9 l 7 17 l -15 17 z",0xffdd83,0x773949,1.7f);
    Wash("7 17 l 7 9 l 15 9 z",0xfff5cf,0x834c41,1.1f);
    Nib("-10 7 l 1 7",0xb3775c,1.2f);Nib("-10 11 l -3 11",0xb3775c,1.2f);
    Dot(-3,-1,9,2.4f,cream);Wash("-12 -1 c -9 8 4 8 6 -1 z",0xe9705a,0x954e3f,1.15f);
    Nib("-7 -3 c -10 -8 -4 -6 -7 -10",0xffffff,1.8f);Nib("-2 -3 c -5 -6 0 -7 -2 -10",0xffffff,1.8f);
    HeartSymbol(9,-7,4.7f,rose,redInk);
    Card(-7,-19,14,6,rim,3);Card(-6,-18,12,4,BGC(0xf0957c),2);
  }else if(id==1){
    g.RotateTransform(37);
    Stroke(0,-1,0,18,8,rim);Stroke(0,10,5,10,6,rim);Stroke(0,16,7,16,6,rim);
    Stroke(0,-1,0,18,5,sun);Stroke(0,10,5,10,3,sun);Stroke(0,16,7,16,3,sun);
    Stroke(-1,3,-1,17,1,gleam);Dot(0,-7,11,11,rim);Dot(0,-7,9.3f,9.3f,sun);
    BGO(0,-7,8,0xffefad,255,1.6f);HeartSymbol(0,-7,5.3f,rose,rim);
    Nib("-3 -14 c -10 -27 -17 -15 -8 -12",0xaa3941,2.1f);
    Wash("-9 -14 l -17 -11 l -14 -7 l -7 -12 l -9 -3 l -4 -4 l -6 -14 z",0xe65b53,0x853b43,1.1f);
  }else if(id==2||id==3){
    g.RotateTransform(id==2?-14:12);
    if(id==3){Card(-17,-15,35,24,rim,5);Card(-15,-13,31,20,BGC(0xf1a64c),3);}
    Card(-21,-12,42,26,rim,6);Card(-19.4f,-10.4f,38.8f,22.8f,id==2?BGC(0x71c8be):BGC(0xe97672),5);
    Rect(-18,-7,36,16,cream);for(int j=-8;j<=10;j+=5)Stroke(10,j,10,j+2,1,rim);
    if(id==2){
      Card(-14,-5,17,11,sepia,4);Rect(-12,-3,5,4,teal);Rect(-5,-3,6,4,teal);
      Dot(-10,6,2,2,ink);Dot(-1,6,2,2,ink);Dot(6,1,1.5f,1.5f,rose);
    }else{
      Medal(-5,1,6,true);for(int j=-15;j<9;j+=5){Dot(j,-8,1,1,cream);Dot(j,10,1,1,cream);}
    }
    Stroke(13,-4,16,-4,1,rim);Stroke(13,-1,16,-1,1,rim);Stroke(13,3,15,3,2,rose);
  }else{
    g.RotateTransform(17);
    BGO(0,4,12.2f,0x733d40,255,7.2f);BGO(0,4,12.2f,0xf2a338,255,4.7f);BGO(0,4,13.2f,0xffec89,255,1.7f);
    Wash("-11 -13 l -6 -19 l 6 -19 l 11 -13 l 0 -4 z",0xb0edf3,0x773949,1.6f);
    Wash("-5 -13 l 0 -19 l 5 -13 l 0 -5 z",0xfffdf1,0x6abac6,.8f);
    Nib("-10 -13 l 10 -13",0x6ca3b8,1);Star(12,8,4.8f,Color.White);
  }
  g.Restore(st);
 }
 void FloatingMemory(Prize prize){
  float p=prize.x,h=prize.y+Sin(time*3)*4;
  Glow(p,h,46,gold);Dot(p,h,26,26,BGC(0x702f50,221));BGO(p,h,25,0xffe8b6,244,1.45f);
  for(int j=0;j<3;j++){
   float u=j*2.0944f+time*.87f;Star(p+Sin(u)*30,h+Sin(u+1.571f)*30,3.4f+Sin(u*5)*1.5f,cream);}
  Token(prize.kind-10,p,h,1);
 }
 void MemoryHud(){
   if(!Run)return;
   Scrap(632,72,175,33,BGC(0x4c3147,232),true);
   Txt("回忆",641,79,13,cream);
   for(int i=0;i<5;i++){
    float p=688+i*26;
    Dot(p,88,10,10,BGC(0x251d31,135));
    if((runMask&(1<<i))!=0)Token(i,p,88,.53f);
    else Txt((i+1).ToString(),p,80,12,BGC(0xffd7bc),true);
   }
   if(talk.Count>0)return;
   if(time-foundAt<2.4f){
    float a0=Smooth((time-foundAt)*5)*(1-Smooth((time-foundAt-2)*2.5f));
    var st=g.Save();g.TranslateTransform(1020-298*a0,115);
    Scrap(0,0,254,63,blushPaper,true);Token(toastId,32,31,1);
    Txt("收入回忆相册     "+memories+" / 5",62,8,13,redInk);
    Txt(photoTitles[toastId],62,28,17,sepia,false,true);g.Restore(st);
   }else if(time-lampAt<1.6f){
    Scrap(637,114,166,30,BGC(0x34545a,237));
    Txt(storageError?"本次仅临时存档":"已保存  ·  "+SaveLabel,720,120,13,cream,true);
   }
 }
}
