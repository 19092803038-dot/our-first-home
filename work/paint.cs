using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Windows.Forms;
partial class Love {
Graphics g;
Color cream=Color.FromArgb(255,245,218),pink=Color.FromArgb(252,166,146),ink=Color.FromArgb(54,42,58),gold=Color.FromArgb(255,210,119),dark=Color.FromArgb(225,45,37,56),teal=Color.FromArgb(133,230,206),warn=Color.FromArgb(241,89,78);
void Rect(float l,float top,float w,float h,Color col){using(var brush=new SolidBrush(col))g.FillRectangle(brush,l,top,w,h);}
void Dot(float p,float h,float rx,float ry,Color col){using(var brush=new SolidBrush(col))g.FillEllipse(brush,p-rx,h-ry,2*rx,2*ry);}
void Stroke(float l,float h,float r,float k,float width,Color col){using(var pen=new Pen(col,width)){pen.StartCap=pen.EndCap=LineCap.Round;g.DrawLine(pen,l,h,r,k);}}
void Poly(Color col,params float[] f){using(var brush=new SolidBrush(col))g.FillPolygon(brush,BGPts(f));}
void Card(float l,float h,float w,float v,Color col,int r=10){
 using(var path=new GraphicsPath())using(var br=new SolidBrush(col)){
  path.AddArc(l,h,r,r,180,90);path.AddArc(l+w-r,h,r,r,270,90);path.AddArc(l+w-r,h+v-r,r,r,0,90);path.AddArc(l,h+v-r,r,r,90,90);path.CloseFigure();g.FillPath(br,path);}}
Dictionary<int,Font> fonts=new Dictionary<int,Font>();
void Txt(string s,float l,float h,float sz,Color col,bool center=false,bool title=false){
 int key=(int)(sz*2)+(title?500:0);Font f;
 if(!fonts.TryGetValue(key,out f)){f=new Font(title?"KaiTi":"Microsoft YaHei",sz,FontStyle.Bold,GraphicsUnit.Pixel);fonts[key]=f;}
 using(var b0=new SolidBrush(col))g.DrawString(s,f,b0,center?l-g.MeasureString(s,f).Width/2:l,h);}
void Glow(float p,float h,float r,Color col){for(int i=4;i>0;i--)Dot(p,h,r*i/4,r*i/4,Color.FromArgb(28,col));}
void Star(float p,float h,float r,Color col){Poly(col,p-r,h,p-r*.17f,h-r*.21f,p,h-r*1.23f,p+r*.17f,h-r*.21f,p+r,h,p+r*.17f,h+r*.21f,p,h+r*1.23f,p-r*.17f,h+r*.21f);}
void Coin(float p,float h,float sz,bool spin){
 if(spin)h+=Sin(time*3+p*.01f)*3;
 var st=g.Save();g.TranslateTransform(p,h);g.ScaleTransform(sz/14,sz/14);
 if(spin){Glow(0,0,19,gold);g.ScaleTransform(.4f+.60f*Math.Abs(Sin(time*2.46f+p*.003f)),1);}
 Dot(0,1,14.5f,15,BGC(0x934529));Dot(0,0,13.4f,14,BGC(0xffd276));Dot(0,-1,11.1f,11.6f,BGC(0xe98b3d));Dot(0,.4f,10,10.8f,BGC(0xffb441));
 Stroke(-4,-6,0,-1,2.5f,cream);Stroke(4,-6,0,-1,2.5f,cream);Stroke(0,-1,0,6,2.4f,cream);Stroke(-3,1,3,1,2,cream);Stroke(-3,4,3,4,1.8f,cream);
 Star(-7,-9,4,Color.White);g.Restore(st);}
void Letter(float p,float h,float w){
 var st=g.Save();g.TranslateTransform(p,h);g.RotateTransform(-7);g.ScaleTransform(w/40,w/40);
 Glow(0,0,32,pink);Card(-21,-14,42,29,ink,6);Card(-19,-12,38,25,cream,5);
 Stroke(-18,-11,0,3,2,BGC(0xb6806b));Stroke(18,-11,0,3,2,BGC(0xb6806b));Txt("♥",0,-11,14,warn,true);g.Restore(st);}
void Bill(float p,float h,float w,float angle=0,bool red=true){
 var st=g.Save();g.TranslateTransform(p,h);g.RotateTransform(angle);g.ScaleTransform(w/48,w/48);
 Rect(-24,-53,48,53,red?BGC(0x973743):ink);Rect(-22,-51,44,49,cream);Rect(-22,-51,44,8,red?warn:teal);
 for(int i=0;i<4;i++)Rect(-16,-38+i*5,31-i%2*8,2,BGC(0xc29c9a));
 Txt("还款",2,-19,11,red?BGC(0xb74149):ink,true);g.Restore(st);}
void Stamp(float p,float h,float scale){
 var st=g.Save();g.TranslateTransform(p,h);g.ScaleTransform(scale,scale);
 Dot(0,-118,28,24,ink);Dot(0,-118,25,21,BGC(0xa34748));Dot(-6,-125,12,5,pink);
 Rect(-13,-106,26,44,ink);Rect(-10,-107,20,44,BGC(0x9a4942));Card(-67,-77,134,40,ink,14);
 Card(-63,-73,126,31,BGC(0xc57050));Rect(-76,-55,152,54,ink);Rect(-72,-51,144,44,BGC(0xb63f43));
 Rect(-68,-47,136,2,pink);Rect(-68,-13,136,2,pink);Txt("限 期 还 款",0,-44,21,cream,true);g.Restore(st);}
void Alert(float p,float h,float w,bool tall){
 if(tall)Rect(p-w/2,h-360,w,360,Color.FromArgb(33+(int)(Sin(time*11)*15),warn));
 Rect(p-w/2,h-6,w,6,warn);float v=h-28+Sin(time*12)*3;
 Poly(warn,p-10,v-10,p+10,v-10,p,v+7);Txt("!",p,v-14,12,cream,true);}
void DrawLedge(Ledge l){
 float p=l.x,h=l.y,w=l.w;
 if(l.Gone||p>camX+1060||p+w<camX-60)return;
 if(l.type=="roof"){
 float depth=Math.Max(146,580-h-camY);Rect(p,h,w,depth,ink);Rect(p+4,h+19,w-8,depth-20,BGC(0x514556));
 for(int i=0;i<5;i++){Rect(p+4,h+28+i*32,w-8,2,BGC(0x413749));for(float j=p+43+(i%2)*62;j<p+w-9;j+=124)Rect(j,h+29+i*32,2,30,BGC(0x413749));}
 Rect(p,h+12,w,12,BGC(0x362d43));Card(p-2,h-1,w+4,17,ink,5);Rect(p+1,h+1,w-2,11,BGC(0xae7c72));Rect(p,h,w,4,BGC(0xffd7a5));for(float i=p+70;i<p+w;i+=70){
 if(i<camX-10||i>camX+1100)continue;
 Stroke(i,h+3,i+1.8f,h+12,1.5f,BGC(0x705460));float r=Sin(i*5);
 Stroke(i-62,h+5,i-39+r*14,h+5+r,.96f,BGC(0xffdaae,138));
 Stroke(i-53,h+11,i-8,h+10,.71f,BGC(0x643e48,125));
 Stroke(i-7,h+3,i-5,h+6,.8f,BGC(0x754955));Stroke(i-5,h+6,i-9,h+7,.75f,BGC(0x754955));
 Stroke(i-39,h+17,i-17,h+18,1,BGC(0x99716a,124));
 Stroke(i-24,h+32,i-22,h+42,2,BGC(0xb07772,39));
 Stroke(i-21,h+32,i-18,h+36,1,BGC(0xb07772,59));}
 }else{
 bool broken=l.type=="fragile";float z=l.timer>0?Sin(time*45)*2:0;h+=z;
 for(int i=2;i>=0;i--){float j=i*6;Rect(p+j,h+j,w-2*j,12,ink);Rect(p+j+2,h+j+2,w-2*j-4,8,i==0?cream:BGC(0xc4abab));}
 Rect(p+13,h,w*.18f,12,broken?warn:BGC(0xa57569));Rect(p+w-43,h,28,12,broken?warn:teal);
 if(broken){for(int i=1;i<=2;i++){float q=p+i*w/3;Stroke(q,h,q-7,h+9,3,ink);Stroke(q-7,h+9,q+6,h+15,3,ink);Stroke(q+6,h+15,q,h+24,3,ink);}Rect(p,h-2,w*(1-l.timer/.69f),4,warn);}
 if(l.type=="lift"){Txt("▲    ▲    ▲",p+w/2,h+22,18,teal,true);Glow(p+w/2,h+15,42,teal);}
 }}
float PathY(float p){foreach(var l in floors)if(l.type=="roof"&&l.Covers(p))return l.y;return 420;}
void DrawPursuit(){
 bool tower=scene==5;
 float edge=chase-camX,dist=x-chase,near=Smooth(1-(dist-23)/195);
 float alert=Smooth(pursuitAge/.26f)*(1-Smooth((edge+26)/96));
 if(pursuitBack>0)alert=0;
 // Mark the incoming chase on the left edge without replacing story text.
 if(alert>.001f&&pursuitAge<3.14f){
  float pulse=.5f+.5f*Sin(pursuitAge*11);
  float strength=alert*(.73f+.27f*pulse);
  float cy=280-camY;
  using(var tint=new LinearGradientBrush(new RectangleF(camX-1,cy-100,87,200),BGC(0xc14949,(int)(109*strength)),BGC(0xda655a,0),0f))
   g.FillRectangle(tint,camX,cy-280,85,560);
  for(int j=0;j<3;j++){
   float wave=(pursuitAge*1.58f+j*.3333f)%1;
   float u=camX+10+55*wave;
   var col=BGC(0xffb080,(int)(246*strength*Sin(wave*3.141593f)));
   Stroke(u,cy-10,u+9,cy,3.5f,col);Stroke(u+9,cy,u,cy+10,3.5f,col);
  }
  float pos=camX+26;BGE(pos,cy-41,14,14,0x44293e,(int)(235*strength));
  BGE(pos,cy-41,11,11,0xcf4943,(int)(255*strength));
  BGL(pos,cy-48,pos,cy-40,3,0xffedba,(int)(255*strength));BGE(pos,cy-35,1.7f,1.7f,0xffedba,(int)(255*strength));
 }
 if(edge< -52||edge>1500)return;
 float h=pursuitBottom-camY;
 if(tower){
  float height=219+41*near;
  float reach=height*(.566f+.098f*Sin(time*9));
  float origin=chase-reach;
  if(origin+height*.76f<camX||origin-height*.58f>camX+1000)return;
  // A twisting roll of statements carries the monster across rooftop gaps.
  float baseY=h+5*Sin(t*4.5f);
  for(int j=0;j<4;j++){
   float u=(t*1.2f+.25f*j)%1;
   float v=baseY-3+u*29;
   float a=origin+height*.32f-u*height*.16f;
   using(var pen=new Pen(BGC(0x49283f,(int)(187*(1-u))),12-7*u)){
    pen.StartCap=pen.EndCap=LineCap.Round;
    g.DrawBezier(pen,a,v,a-31,v+16,a-104,v-18,a-178,v+6);
    pen.Width=1.4f;pen.Color=BGC(0xffce91,(int)(206*(1-u)));
    g.DrawBezier(pen,a+4,v-4,a-31,v+13,a-104,v-23,a-178,v+3);
   }
  }
  for(int j=0;j<8;j++){
   float u=(j*.124f+t*.85f)%1;
   var scrap=g.Save();g.TranslateTransform(origin+height*.37f-u*197,baseY+6+Sin(7*u+j)*12);
   g.RotateTransform(Sin(7*u+j)*21);
   Wash("-13 -4 l 8 -4 l 11 3 l -12 3 z",0xe4bb9e,0x713541,1,(int)(232*Sin(3.14159f*u)));
   Nib("-8 -1 l 5 -1",0xa75153,.83f,(int)(201*Sin(3.14159f*u)));g.Restore(scrap);
  }
  Monster(origin,baseY,height,5,t%1);
 }else{
  // Fan the notices out behind the front sheet. The front follows the
  // contact point so the danger is visible even near a jump apex.
  for(int i=6;i>=0;i--){
   float z=t*4.1f+i*2.24f;
   float u=chase-35-i*19+5*Sin(z*.77f);
   float yy=h-21-(i%3)*55+18*Sin(z);
   float w=55+(i%2)*8+near*8;
   if(u+w<camX||u-w>camX+1000)continue;
   Bill(u,yy,w,8+11*Sin(z));
   if(i<3)for(int j=0;j<2;j++)Stroke(u-31,yy-20-j*9,u-44-j*12,yy-19-j*9,1.6f,BGC(0xffdeb0,177));
  }
 }
}
void StreetItems(){
 foreach(var l in floors)DrawLedge(l);
 foreach(float p in pads){
  float h=PathY(p);Rect(p-42,h-11,84,11,ink);Rect(p-39,h-10,78,7,teal);
  for(int j=0;j<3;j++){float z=h-22-j*9+3*Sin(5*time);Stroke(p-13,z,p,z-6,4,teal);Stroke(p+13,z,p,z-6,4,teal);}}
 for(int i=0;i<saves.Count;i++){
  float p=saves[i],h=PathY(p);if(p<camX-60||p>camX+1050)continue;
  Stroke(p,h,p,h-144,5,ink);Stroke(p-13,h-141,p+13,h-141,4,ink);Dot(p,h-156,14,17,ink);Dot(p,h-156,11,14,i<saveIndex?teal:gold);
  Glow(p,h-155,34,i<saveIndex?teal:gold);Rect(p-9,h-8,18,8,ink);}
 foreach(var o in dangers){
  float p=ObjX(o),h=ObjY(o);if(p<camX-250||p>camX+1210)continue;
  if(o.type=="stamp"){float z=(t+o.delay)%3.8f;if(z>.35f&&z<1.69f)Alert(p,o.y,162,true);Stamp(p,h,.98f);}
  else if(o.type=="bill"||o.type=="slide"){Glow(p,h-21,32,warn);Bill(p,h,47,Sin(t*4)*8);if(o.type=="slide"){for(int i=1;i<4;i++)Stroke(p-22,h-10*i,p-34-i*2,h-10*i,2,cream);}}
  else{
   if(o.type=="pend"){Stroke(o.x,o.y-197,p,h-25,5,ink);Dot(o.x,o.y-197,9,9,warn);}
   Dot(p,h-26,27,27,ink);Dot(p,h-26,24,24,BGC(0xa43c47));Dot(p,h-26,19,19,BGC(0xffd1b4));
   for(int j=0;j<8;j++){float k=j*.7854f;Dot(p+15*Sin(k),h-26+15*Sin(k+1.57f),1,1,ink);}
   Stroke(p,h-26,p+10*Sin(t*4),h-26+10*Sin(t*4+1.57f),3,ink);Stroke(p,h-26,p,h-39,2,ink);Dot(p,h-26,3,3,warn);
   Poly(warn,p-19,h-46,p-23,h-58,p-10,h-52);Poly(warn,p+19,h-46,p+23,h-58,p+10,h-52);}
 }
 if((scene==4||scene==5)&&pursuitAge>0)DrawPursuit();
 if(scene==9){
  if(help<2){float p=Gate();Glow(p,PathY(p)-55,33,gold);Txt("♥",p,PathY(p)-70,25,gold,true);}
  if(x>endX-800){float p=endX+173,h=PathY(endX);Monster(p+174,h,335,0,0);float f=task==1?anim/2:1;
   for(int i=0;i<23;i++){float u=i/23f;Bill(p+Sin(time*7+i*1.82f)*(42+u*69)*(2-f),h-385*u,Math.Max(1,f*(26+u*32)),i*23+time*160);}}}
}
void Attack(){
 if(Skill==0){
  if(clock<1.12f){for(int j=0;j<8;j++)Alert(j*95+53,433,86,false);}
  else {float p=Sweep();for(int j=3;j>=0;j--)Bill(p+j*24,433-j*4,46,5+j*7);}}
 if(Skill==1||Skill==2){
  for(int j=0;j<8;j++)if(Lane(j)){
   float p=55+j*94,r=Rain(j);if(r<433)Alert(p,433,81,true);
   if(Skill==2)p+=Math.Max(0,322-r)*.37f*(j%2==0?1:-1);
   if(r>-10)Bill(p,r,49,Sin(j+t)*9);}}
 if(Skill==3){
  for(int j=0;j<2;j++){
   float p=Spike(j);if(p>773){if(p<1170)Txt("震",707,354,32,warn,true);continue;}
   for(int m=0;m<6;m++){float q=p+m*19;float h=49-m*6;Poly(m%2==0?warn:gold,q-19,433,q+3,433-h,q+27,433);}}}
 if(Skill==4)GustArt();
 if(Skill==5){
  if(clock<1.66f)Alert(target,433,230,true);
  Stamp(target,StampY(clock),1.51f);}
}
}
