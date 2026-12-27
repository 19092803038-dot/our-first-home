using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Globalization;
partial class Love {
const int cocoa=0x53343b,skin=0xffdbbc,hair=0x28232f,tan=0xe7c7ac;
Dictionary<string,GraphicsPath> brushes=new Dictionary<string,GraphicsPath>();
GraphicsPath Sketch(string d){
 GraphicsPath path;if(brushes.TryGetValue(d,out path))return path;
 path=new GraphicsPath();var a1=d.Split(' ');
 int k=0;Func<float> val=()=>float.Parse(a1[k++],CultureInfo.InvariantCulture);
 PointF prev=new PointF(val(),val());while(k<a1.Length){
 string op=a1[k++];if(op=="z"){path.CloseFigure();continue;}
 if(op=="l"){var p=new PointF(val(),val());path.AddLine(prev,p);prev=p;}
 if(op=="c"){var u=new PointF(val(),val());var w=new PointF(val(),val());var p=new PointF(val(),val());path.AddBezier(prev,u,w,p);prev=p;}}
 brushes[d]=path;return path;}
void Inked(GraphicsPath path,int col,int edge,float thick,int opacity=255){
 if(hitLight>0)col=ImpactTint(col);if(col>=0)using(var br=new SolidBrush(BGC(col,opacity)))g.FillPath(br,path);
 if(edge>=0)using(var pen=new Pen(BGC(edge,opacity),thick)){pen.LineJoin=LineJoin.Round;pen.StartCap=pen.EndCap=LineCap.Round;g.DrawPath(pen,path);}}
void Wash(string d,int col,int edge=cocoa,float width=1.04f,int alpha=255){Inked(Sketch(d),col,edge,width,alpha);}
void Nib(string d,int col,float w=.79f,int alpha=255){Wash(d,-1,col,w,alpha);}
void InitActors(){}
void Ringlet(float h,float sway){
 var st=g.Save();
 // The roots remain behind the ears. Only the loose lower lengths turn in the wind.
 g.TranslateTransform(-9,h-13);g.RotateTransform(sway*.74f);g.ScaleTransform(.91f,.96f);
 float wave=Sin(time*3.42f+1.7f);
 var windspun=g.Save();g.TranslateTransform(-8,16);g.RotateTransform(sway*.22f+wave*5);
 Nib("0 -6 c -25 13 2 23 -20 36 c -28 41 -23 49 -18 49",0x633944,.81f);
 Wash("2 -1 c -18 4 -11 20 -18 25 c -23 31 -22 35 -20 40 c -22 36 -13 35 -11 29 c -18 46 -2 43 -8 51 c 1 50 -1 43 8 36 c 18 30 22 24 19 12 l 13 0 z",0x593741);
 Nib("-4 4 c -11 14 -6 20 -17 29",0x9b6255,.89f);
 Nib("-1 27 c -14 35 3 41 -9 51",0x352331,.69f);
 g.Restore(windspun);
 Wash("5 -16 c -16 -13 -6 7 -14 17 c -21 25 -16 40 -23 43 c -17 44 -15 39 -14 36 c -18 43 -8 57 3 54 c -3 52 -1 46 5 42 c 7 46 7 52 4 53 c 17 50 19 39 17 31 c 25 25 22 16 20 10 l 13 -14 z",0x593a42);
 Wash("-1 -9 c -5 11 -18 33 -10 41 c -3 50 4 32 4 24 c 8 36 10 42 5 47 c 21 35 11 15 16 4 l -2 -12 z",0x3e2936,-1);
 Nib("-1 -10 c 0 8 -14 21 -12 32",0x885554,1.13f);
 Nib("4 13 c -8 36 1 37 -6 45",0xa46a56,.72f);
 Nib("-8 8 c -18 14 -25 28 -21 36",cocoa,.67f);
 Nib("16 5 c 28 23 12 32 19 41",cocoa,.68f);
 Nib("11 5 c 2 15 10 36 3 39",0x956054,.82f);g.Restore(st);}

void Face(bool boy,float mood){
 var ss=g.Save();if(!boy)g.ScaleTransform(.97f,.97f);
 Wash("-15 -24 c -12 -40 12 -39 16 -25 c 18 -20 18 -19 18 -13 c 19 -10 19 -5 15 -3 c 13 -1 10 1 8 1 c 2 1 -6 -4 -9 -9 c -15 -5 -18 -13 -15 -24 z",skin);
 Wash("-14 -19 c -9 -29 -6 -33 1 -30 l 16 -21 l 17 -15 c 14 -18 12 -18 10 -24 l 11 -17 c 7 -18 4 -22 4 -22 c 3 -17 2 -16 -3 -15 l -6 -8 l -8 -11 c -11 -15 -14 -9 -13 -15 z",0xe8a889,-1);
 Wash("-6 -12 c -10 -17 -14 -12 -11 -9 c -10 -6 -7 -6 -5 -6",skin,cocoa,.8f);
 Nib("-10 -11 c -8 -12 -8 -10 -7 -9",0xb76e64,.7f);
 if(!boy)Dot(-8,-6,1.05f,1.05f,gold);
 bool shut=(time+(boy?1.2f:0))%4.77f<.12f||mood>1;
 for(int i=0;i<2;i++){
  float u=i==0?3.1f:14.4f;var st=g.Save();g.TranslateTransform(u,-12);if(i==1)g.ScaleTransform(.75f,.93f);
  Dot(-.7f,3.9f,3.8f,1.56f,BGC(0xf28774,boy?70:110));
  if(mood<=-2){
   var wince=g.Save();if(i==1)g.ScaleTransform(-1,1);
   Nib("-2.6 -1.2 l 2.3 .4 l -2.1 1.6",hair,1.15f);
   Nib("-.5 3.1 l -1.4 4.6",0xd86a5f,.64f);Nib("1 3.3 l 0 4.4",0xd86a5f,.64f);g.Restore(wince);}
  else if(shut)Nib("-2 0 c 0 -2 1 -2 2 0",hair,1.03f);
  else{
   Dot(.2f,0,2.65f,3.12f,BGC(0xfff7df));
   Dot(.5f,.12f,1.91f,2.97f,BGC(0x503338));Dot(.7f,1.68f,1.2f,.94f,BGC(0xa66449));Dot(1,-1.36f,.79f,.79f,Color.White);
   Nib("-2.6 -1.2 c -1.9 -3.5 1 -3.8 2.5 -2.1",hair,boy?1.17f:1.48f);
   Dot(.95f,.4f,.61f,1.42f,BGC(0x2e2230));Dot(-.25f,1.94f,.36f,.33f,BGC(0xffcd93));if(!boy)Nib("-2.7 -1.5 l -3.9 -2.7",hair,.68f);}
  if(mood<=-2)Nib(i==0?"-2 -4.6 c 0 -4.5 1 -5 2.5 -6.2":"-2 -6.6 c -1 -5 0 -4.8 2 -4.2",hair,1.08f);else if(mood<0)Nib("-2 -4.7 l 2 -6",0x734340,.85f);else Nib("-2.6 -5.5 c -1 -6.2 1 -6 2.8 -5.1",0x754744,.82f);
  g.Restore(st);}
 Nib("10 -9 l 10.8 -7.9 l 10 -7.6",0xbe7869,.62f);
 if(mood<=-2)Wash("5 -4 c 1 -1 7 -6 8 -5 c 12 -5 10 -2 9 -2.7 l 6 -2.8 z",0x9a4a4b,0x67303d,.66f);else Nib(mood<0?"6 -3.5 c 7 -5 9 -5 10 -4.3":"6 -4.8 c 7 -3.2 9 -3.2 10 -4.5",0x924d4e,.88f);
 if(boy){
  Wash("-9 -6 c -10 0 -16 -4 -17 -9 l -15 -8 c -20 -9 -22 -14 -22 -18 c -21 -17 -20 -17 -19 -17 c -22 -28 -16 -32 -11 -35 c -13 -35 -15 -35 -16 -36 c -8 -36 -7 -41 0 -39 c 4 -42 8 -41 9 -43 c 10 -39 8 -38 7 -38 c 15 -37 16 -33 22 -34 c 20 -32 19 -31 16 -31 c 19 -29 21 -23 25 -23 l 21 -22 l 21 -18 l 19 -19 c 19 -16 18 -15 16 -14 c 18 -20 13 -20 12 -24 c 12 -22 11 -19 10 -18 c 8 -22 6 -23 6 -26 c 4 -22 2 -20 -2 -19 l 0 -22 c -5 -20 -5 -16 -5 -12 c -7 -12 -8 -15 -10 -14 c -15 -13 -12 -7 -9 -6 z",hair);
  Wash("-20 -20 c -18 -32 -4 -37 5 -37 c 11 -37 14 -33 16 -32 c 9 -33 3 -29 -1 -28 l 2 -32 c -7 -27 -9 -28 -12 -22 l -10 -27 c -14 -25 -15 -21 -20 -20 z",0x46404f,-1);
  Nib("-17 -25 c -15 -30 -13 -30 -10 -31",0x83707a,1.04f);Nib("-8 -31 l -5 -32",0x6e5b6a,1.1f);
  Nib("-15 -9 c -18 -14 -13 -15 -14 -18",0x67545c,.78f);
  Nib("-8 -35 c 2 -41 11 -33 15 -33",0x685764,.57f);Nib("6 -27 c 5 -22 0 -19 -3 -18",0x312334,.64f);
  Nib("-4 -24 c -4 -19 -7 -20 -9 -14",0x201a2b,.81f);Nib("11 -30 c 2 -20 10 -22 8 -18",0x1a1927,.85f);
  Nib("1 -37 c -2 -44 -7 -41 -9 -39",hair,.89f);
  Nib("12 -33 c 6 -34 3 -27 0 -26",0x322636,.74f);
 }else{
  Wash("-17 -7 c -18 -17 -25 -28 -12 -36 c -1 -44 16 -37 18 -28 c 4 -18 -3 -14 -4 -7 l -6 -11 c -4 -7 -5 -2 -11 0 c -5 -6 -8 -12 -9 -13 c -14 -15 -13 -7 -10 -7 c -9 2 -14 3 -17 1 c -15 1 -14 -3 -17 -7 z",0x523238);
  Wash("4 -34 c 11 -32 12 -19 18 -17 c 17 -22 15 -22 16 -26 c 19 -21 17 -19 19 -14 c 19 -5 25 -2 22 3 c 27 0 21 -7 21 -14 c 24 -26 18 -36 9 -37",0x523238);
  Wash("-18 -22 c -12 -38 3 -38 10 -34 c -3 -35 -2 -23 -9 -19 l -2 -29 c -5 -26 -9 -23 -9 -23 l -4 -30 z",0x754849,-1);
  Nib("-14 -24 c -11 -30 -7 -33 -3 -33",0xb67768,1.05f);Nib("-11 -31 l -14 -28",0xb87562,.78f);
  Nib("-17 -21 c -2 -30 0 -36 7 -35",0xab6759,.62f);Nib("-6 -13 c 1 -20 9 -18 10 -28",0x462d37,.61f);
  Nib("13 -34 c 9 -42 3 -41 -2 -38",hair,.72f);
  Wash("-13 -5 c -14 1 -12 6 -15 12 c -11 9 -9 1 -10 -7 z",0x49303b,0x53343b,.55f);
  Wash("-16 -21 c -24 -28 -26 -25 -25 -20 l -26 -15 c -23 -16 -20 -17 -18 -19 c -19 -13 -27 -8 -27 -4 l -23 -6 l -21 -4 c -21 -9 -16 -12 -15 -17 z",0x902b3d,cocoa,.8f);
  Wash("-16 -21 l -18 -19 l -16 -16 l -13 -19 z",0xce4951,cocoa,.7f);Nib("-21 -21 l -18 -20",0xf69172,1);
 }
 g.Restore(ss);}
static float ACDist(float x,float y){return (float)Math.Sqrt(x*x+y*y);}
static float ACBlend(float k,float a,float b,float da,float db){
 float u=k*k,v=u*k;
 return a*(2*v-3*u+1)+b*(3*u-2*v)+da*(v-2*u+k)+db*(v-u);
}
// An analytic two-link chain. Both bones have the same immutable length on every frame.
static PointF ACJoint(float x,float y,ref float endX,ref float endY,float length,float side){
 float dx=endX-x,dy=endY-y,d=ACDist(dx,dy);
 if(d<.01f){d=.01f;dy=d;dx=0;}
 float reach=Math.Min(d,2*length-.035f);
 dx/=d;dy/=d;endX=x+dx*reach;endY=y+dy*reach;
 float offset=(float)Math.Sqrt(length*length-reach*reach*.25f)*side;
 var pt=new PointF(x+dx*reach*.5f+dy*offset,y+dy*reach*.5f-dx*offset);

 return pt;
}
PointF Leg(bool boy,bool near,float hip,float phase,float run,float air,float vertical){
 float cycle=phase/6.2831853f;cycle-=(float)Math.Floor(cycle);
 float tx,ty,tilt;
 // 28% of a stride is a planted foot. Per-pixel phase ensures zero slip at full speed.
 if(cycle<.28f){
  tx=(.14f-cycle)*138.00275f;ty=0;tilt=0;
 }else if(cycle<.55f){
  float p=(cycle-.28f)/.27f;
  tx=ACBlend(p,-19.32f,-24,-37.26f,25);ty=ACBlend(p,0,23,8,9);
  tilt=ACBlend(p,0,59,0,10);
 }else if(cycle<.855f){
  float p=(cycle-.55f)/.305f;
  tx=ACBlend(p,-24,21,28,31);ty=ACBlend(p,23,9,10,-26);
  tilt=ACBlend(p,59,-9,11,-17);
 }else{
  float p=(cycle-.855f)/.145f;
  tx=ACBlend(p,21,19.32f,14,-20);ty=ACBlend(p,9,0,-12,-4);
  tilt=ACBlend(p,-9,0,-8,0);
 }
 float rise=Math.Max(0,Math.Min(1,.5f-vertical*.00094f));
 float hx=near?-3.5f:3.5f,hy=hip+3f;
 tx=Mix(Mix(near?-8:8,tx,run),near?18+rise*3:-20-6*rise,air);
 ty=Mix(ty*run,near?8+rise*(boy?20:13):16+rise*2,air);
 tilt=Mix(tilt*run,near?9*rise:boy?37+12*rise:59+7*rise,air);
 float toe=tilt>0?14:7;
 float clearance=(toe*Math.Abs(Sin(tilt*.0174533f))+5*Sin(1.5707963f+tilt*.0174533f)-5);
 float ankleY=-5.43f-Math.Max(ty,clearance);
 // Aim at the shoe opening, a fixed offset above the foot's ground contact.
 float bootX=-Sin(tilt*.0174533f),bootY=Sin(1.5707963f+tilt*.0174533f);
 const float inset=2.9f;
 if(!boy){tx-=bootX*inset;ankleY-=bootY*inset;}
 float length=boy?25.3f:22.45f;
 var knee=ACJoint(hx,hy,ref tx,ref ankleY,length,1);
 float kx=knee.X,ky=knee.Y;
 float ux=(kx-hx)/length,uy=(ky-hy)/length,dx=(tx-kx)/length,dy=(ankleY-ky)/length;
 float w=boy?6.8f:3.95f,cuff=boy?5.92f:3.27f;
 float cx=boy?dx:bootX,cy=boy?dy:bootY;
 float den=ACDist(ux+dx,uy+dy),vx=(ux+dx)/den,vy=(uy+dy)/den;
 if(boy){
 var ss=g.Save();g.TranslateTransform(tx,ankleY);g.RotateTransform(tilt);
 Wash("-6 -4 c -4 -4 -3 -2 0 -3 l 5 -4 c 7 0 12 -1 14 1 c 16 5 12 5 8 5 l -6 5 c -8 3 -7 0 -6 -4 z",near?0x564851:0x362d39,cocoa,.89f);
 Wash("-5 -1 l -2 1 l 3 1 l 5 -1 l 0 -1 z",0x947563,-1,.8f,155);
 Nib("-6 2 c 0 3 6 2 14 2",0xbb8976);Nib("4 -1 l 7 -2",cocoa,.7f);Nib("7 0 l 10 -1",cocoa,.7f);g.Restore(ss);
 }
 using(var path=new GraphicsPath()){
  path.AddBezier(hx-w*uy,hy+w*ux,hx-w*uy+ux*7,hy+w*ux+uy*7,kx-w*uy-ux*4,ky+w*ux-uy*4,kx-w*vy,ky+w*vx);
  path.AddBezier(kx-w*vy,ky+w*vx,kx-w*dy+dx*5,ky+w*dx+dy*5,tx-(cuff+.8f)*dy-dx*6,ankleY+(cuff+.8f)*dx-dy*6,tx-cuff*cy,ankleY+cuff*cx);
  if(boy)path.AddBezier(tx-cuff*cy,ankleY+cuff*cx,tx-4,ankleY+1.5f,tx+4,ankleY+1,tx+cuff*cy,ankleY-cuff*cx);
  else path.AddBezier(tx-cuff*cy,ankleY+cuff*cx,tx-4*cy+1.5f*cx,ankleY+4*cx+1.5f*cy,tx+4*cy+cx,ankleY-4*cx+cy,tx+cuff*cy,ankleY-cuff*cx);
  path.AddBezier(tx+cuff*cy,ankleY-cuff*cx,tx+(cuff+1)*dy-dx*7,ankleY-(cuff+1)*dx-dy*7,kx+w*vy+vx*5,ky-w*vx+vy*5,kx+w*vy,ky-w*vx);
  path.AddBezier(kx+w*vy,ky-w*vx,kx+w*vy-vx*5,ky-w*vx-vy*5,hx+(w+2)*uy+ux*6,hy-(w+2)*ux+uy*6,hx+(w+1)*uy,hy-(w+1)*ux);
  path.AddBezier(hx+(w+1)*uy,hy-(w+1)*ux,hx+5,hy-10,hx-5,hy-10,hx-w*uy,hy+w*ux);
  Inked(path,boy?near?0x38343e:0x2a2632:near?skin:0xe6b097,cocoa,.9f);
  var old=g.Save();g.SetClip(path,CombineMode.Intersect);
  Poly(BGC(boy?0x291f31:0xb96656,boy?91:67),hx-w*uy,hy+w*ux,kx-w*vy,ky+w*vx,tx-cuff*cy,ankleY+cuff*cx,tx-3*dy,ankleY+3*dx,kx-2*vy,ky+2*vx,hx+1,hy);
  if(boy){
   Stroke(kx+4*vy,ky-4*vx,kx,ky+1,.8f,BGC(0x342737));
   Stroke(tx-6*dy-dx*2,ankleY+6*dx-dy*2,tx+6*dy-dx*2,ankleY-6*dx-dy*2,1.1f,BGC(0x6c606b));
   Stroke(tx-3*dy-dx*4,ankleY+3*dx-dy*4,tx-dx*6,ankleY-dy*6,.73f,BGC(0x302638));
  }else{
   // The stocking follows the shin, not the angle of the shoe.
   float rimX=tx-6.6f*dx,rimY=ankleY-6.6f*dy;
   Poly(BGC(near?0xffefd5:0xeed3b9),rimX-6*dy,rimY+6*dx,rimX+6*dy,rimY-6*dx,
       tx+6*dy+4*dx,ankleY-6*dx+4*dy,tx-6*dy+4*dx,ankleY+6*dx+4*dy);
   Stroke(rimX-4*dy,rimY+4*dx,rimX+4*dy,rimY-4*dx,.8f,BGC(0xbe8067));
  }
  g.Restore(old);
  if(!boy)Inked(path,-1,cocoa,.82f);
 }
 if(!boy){
  // The shoe opening overlaps the ankle, pivoting around the same joint.
  var shoe=g.Save();g.TranslateTransform(tx+bootX*inset,ankleY+bootY*inset);g.RotateTransform(tilt);
  Wash("-5.6 -5 c -3.2 -3.8 1 -3.6 4 -5 l 5.7 -5.5 c 6.6 -1.7 9.2 -2.6 11.5 -.4 c 13.5 1.5 13.1 4.5 10.8 4.9 l -5.5 4.9 c -7.7 3.8 -6 -2.4 -5.6 -5 z",near?0x704c4b:0x513b43,cocoa,.94f);
  Wash("-5.7 -3.1 l -3.1 -2.5 l -1 1.5 l -5.9 1.4 z",near?0x9b6c5e:0x785553,-1);
  Nib("-5.8 1.9 c -2.6 2.6 8 2.7 12.1 1.6",0xb27c67,.78f);
  Nib("3.6 -2.1 l 6.2 -3.1",cocoa,.69f);Nib("6.2 -.7 l 8.3 -1.6",cocoa,.69f);
  g.Restore(shoe);
 }
 return knee;
}
void Sleeve(bool boy,bool near,float sx,float sy,float wx,float wy,float bend){
 // The forearm and the sleeve cuff pivot at the same elbow.
 var elbow=ACJoint(sx,sy,ref wx,ref wy,boy?20.3f:19.6f,bend);
 float ex=elbow.X,ey=elbow.Y;
 float dx=wx-ex,dy=wy-ey,len=Math.Max(1,(float)Math.Sqrt(dx*dx+dy*dy));dx/=len;dy/=len;
 wx-=dx*4;wy-=dy*4;
 float ux=ex-sx,uy=ey-sy,u=Math.Max(1,(float)Math.Sqrt(ux*ux+uy*uy));ux/=u;uy/=u;
 float a0=uy+dy,b0=ux+dx,w=boy?5.94f:4.55f,den=Math.Max(.65f,(float)Math.Sqrt(a0*a0+b0*b0));a0/=den;b0/=den;
 var st=g.Save();g.TranslateTransform(wx,wy);g.RotateTransform((float)Math.Atan2(-dx,dy)*57.2958f);
 int shirt=near?0xfff7ed:0xdac6c0,shade=near?0xdac8c3:0xba9fa0;
 int arm=near?skin:0xe9b79f;
 if(!boy)g.ScaleTransform(.735f,1);
 Wash("-3 -3 c -.8 -3 2 -3 2 -2 l 2.8 0 c 2.9 1 5 2 3 4 l 1.8 6 c 1.3 7.3 -2.2 7 -3.1 5.2 c -4 4.2 -3.5 2 -3 1 z",arm,cocoa,.77f);
 Nib("-2 5 c -1 4 1 4 1 6",0xc38577,.47f);Nib(".9 2.3 l 2.7 4",0xaf675e,.55f);
 Wash("-4.1 -13 c -4.8 -9 -3.1 -5 -2.9 1 l 2 1 c 3.2 -4 4 -8 4 -13 z",arm,cocoa,.77f);
 Wash("-3.5 -10 l -2.5 0 l -1 -3 l -1 -9 z",0xd28d7e,-1,.5f,89);
 g.Restore(st);
 // The man's shirt is rolled to the elbow. The gathered woman's sleeve narrows below it.
 float end=boy?5.6f:8.35f;
 float fx=ex+dx*end,fy=ey+dy*end;
 float puff=boy?1.41f:1.9f;
 float hem=boy?5:3.38f, cap=boy?9:7.45f;
 using(var path=new GraphicsPath()){
  path.AddBezier(sx-uy*w,sy+ux*w,sx-uy*(w+puff)+ux*6,sy+ux*(w+puff)+uy*6,ex-a0*w-b0*6,ey+b0*w-a0*6,ex-a0*w,ey+b0*w);
  path.AddBezier(ex-a0*w,ey+b0*w,ex-a0*w+b0*3,ey+b0*w+a0*3,fx-dy*(w+1)-dx*2,fy+dx*(w+1)-dy*2,fx-dy*hem,fy+dx*hem);
  path.AddLine(fx-dy*hem,fy+dx*hem,fx+dy*hem,fy-dx*hem);
  path.AddBezier(fx+dy*hem,fy-dx*hem,fx+dy*w-dx*3,fy-dx*w-dy*3,ex+a0*w+dx*4,ey-b0*w+dy*4,ex+a0*w,ey-b0*w);
  path.AddBezier(ex+a0*w,ey-b0*w,ex+a0*(w+puff)-ux*6,ey-b0*(w+puff)-uy*6,sx+uy*(w+puff)+ux*4,sy-ux*(w+puff)+uy*4,sx+uy*w,sy-ux*w);
  path.AddBezier(sx+uy*w,sy-ux*w,sx+uy*w-ux*cap,sy-ux*w-uy*cap,sx-uy*w-ux*cap,sy+ux*w-uy*cap,sx-uy*w,sy+ux*w);
  Inked(path,shirt,cocoa,boy?.89f:.79f);
  var q=g.Save();g.SetClip(path,CombineMode.Intersect);
  Poly(BGC(shade,175),sx-uy*w,sy+ux*w,ex-a0*w-b0*4,ey+b0*w-a0*4,fx-dy*hem,fy+dx*hem,ex+dx*.3f,ey+dy*.3f,ex-uy*3-ux*5,ey+ux*3-uy*5);
  g.Restore(q);
 }
 var cuff=g.Save();g.TranslateTransform(fx,fy);g.RotateTransform((float)Math.Atan2(-dx,dy)*57.2958f);
 if(boy){
  Wash("-6 -2 c -2 -3 4 -2 5 -3 l 5 1 c 1 2 -3 2 -6 1 z",shirt,cocoa,.77f);
  Nib("-5 0 l 3 -.5",0xc1aba7,.68f);
 }else{
  Wash("-3.65 -2 c -1.4 -1.5 1 -1.5 3.65 -2 l 3 1.45 c 1 1.8 -1 1.7 -3.25 1.45 z",shirt,cocoa,.66f);
  Nib("-1.5 -2 l -2.8 -4.4",0xb89593,.53f);Nib("1 -2 l 1.7 -5.7",0xb89593,.56f);
 }
 g.Restore(cuff);
 Stroke(ex-a0*(boy?4:2.85f)-ux*3,ey+b0*(boy?4:2.85f)-uy*3,ex,ey,boy?.74f:.56f,BGC(0xb89595));
 if(near)Stroke(sx-uy,sy+ux,ex-a0*2-ux*7,ey+b0*2-uy*7,1.47f,BGC(0xffffff,205));
 if(boy)Stroke(ex-a0*2-ux*3,ey+b0*2-uy*3,ex-a0*3-ux*6,ey+b0*3-uy*6,.61f,BGC(0xb59791));
 else Stroke(sx+2.95f*uy,sy-2.95f*ux,sx+2*uy+ux*4,sy-2*ux+uy*4,.51f,BGC(0xcbb1ad));
}
}



