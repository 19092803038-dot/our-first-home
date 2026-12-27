using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Love {
void Outfit(bool boy,float full,float phase,float jump){
 if(boy){
  // Pressed linen shirt, open point collar and a half-tuck over the belt.
  Wash("-8 -39 c -16 -38 -16 -33 -15 -25 c -13 -16 -16 -10 -15 -6 l -16 -3 l -14 1 c -10 3 6 0 12 1 l 13 -3 l 12 -6 c 13 -15 18 -24 12 -32 l 5 -38 z",0xfff7e9);
  Wash("-13 -33 c -10 -18 -10 -13 -5 -7 l -8 -9 l -7 -5 l -2 -2 l -13 -1 l -13 -3 l -12 -7 z",0xc5b3b5,-1);
  Wash("5 -33 c 11 -25 10 -9 10 -7 l 2 -12 c 3 -7 7 -5 8 -4 l 4 -1 l 11 0 l 12 -4 l 11 -6 c 14 -20 17 -27 10 -34 z",0xe4d6d1,-1);
  Wash("-5 -43 l 4 -43 l 5 -36 l 3 -31 l -5 -36 z",0xf1b794,cocoa,.72f);
  Wash("-5 -41 l 4 -39 l 3 -35 l -4 -37 z",0xc68170,-1,.8f,143);
  Wash("-6 -40 c -5 -37 0 -34 3 -33 l 0 -27 l -10 -35 l -9 -39 z",0xfff8ef,cocoa,.8f);
  Wash("3 -33 l 4 -39 l 7 -37 l 11 -29 l 7 -31 l 5 -30 z",0xf8eee6,cocoa,.79f);
  Nib("3 -33 c 5 -24 3 -16 5 -3",0x9a7876,.66f);
  Nib("5 -30 c 7 -23 5 -11 7 -5",0xd5b9ad,.6f);
  Nib("-8 -33 l -1 -26 l 2 -31",0xc5ada9,.65f);
  Nib("-8 -6 l -2 -4",0x977479,.7f);Nib("8 -9 l 12 -14",0xb29594,.65f);
  for(int i=0;i<3;i++){Dot(5+i*.4f,-25+i*8,.8f,.87f,BGC(0xac9190));Dot(5+i*.4f,-25.1f+i*8,.38f,.47f,BGC(0xfff7ed));}
  Wash("-14 -1 c -9 0 7 -1 12 -2 l 12 1 c 9 3 -9 5 -14 3 z",0x382d35,cocoa,.7f);
  Wash("1 -1 l 7 -1 l 7 2 l 1 2 z",0x46373b,0xc7936b,.78f);
  Nib("-7 -.5 l -7 3",0x75717a,.75f);
 }else{
  // The square neckline and ruched seams are locked to the shoulders, below the jawline.
  Wash("-7 -37 c -13.6 -35.5 -14 -26 -12 -18 c -12 -12 -10 -10 -11 -7 l -11 -1 l 11 0 l 10 -7 c 12 -14 16 -23 11 -30 c 11 -34 8 -35 5 -36 z",0xfff7eb);
  Wash("-6.5 -35 c -5.2 -35 -4.5 -37 -5 -42 l 3 -42 c 3 -38 4 -36 7 -35 l 8 -31 l -5 -31 z",0xf9c7a6,cocoa,.73f);
  Wash("-4 -40 l 3 -40 l 3 -36.6 c 1 -37 -1 -36.3 -4 -38 z",0xcc8d7a,-1);
  Nib("-5 -33 c -4 -33 -2 -32 -.5 -32.5",0xdb9381,.55f);Nib("5 -32.6 l 7 -33.3",0xdb9381,.53f);
  Wash("-10 -31 c -11 -26 -9 -10 -3 -9 l -5 -13 l -3 -14 l 0 -6 l -9 -5 l -11 -12 z",0xd6c4bf,-1);
  Wash("8 -29 c 9 -24 6 -19 10 -13 c 5 -13 6 -10 3 -8 l 9 -7 l 11 -12 l 13 -27 z",0xf1e2d8,-1);
  Nib("-6 -28 c -2 -27 5 -29 10 -28",0xd2b4af,.73f);
  Nib("-3 -29 l -3 -25",0xc4a5a1,.72f);Nib("1 -29 l 2 -25",0xd0afaa,.72f);
  Nib("6 -29 l 5 -26",0xc4a5a1,.69f);Nib("-5 -15 l -3 -9",0xb09091,.69f);
  Nib("8 -12 l 6 -9",0xc59e99,.7f);
 }
}

void ACSkirt(float hip,float run,float stride,float air,PointF ka,PointF kb){
 float edge=Math.Max(ka.X,kb.X)+6.8f;
 float kneeH=Math.Min(ka.Y,kb.Y)-hip;
 float front=Math.Max(19,edge);
 float left=-21.5f-run*13-air*4+Sin(time*2.25f)*.65f;
 float k=Math.Min(23,Math.Max(-2,kneeH-4));
 float h=37.5f-run*3.4f-air*6.8f;
 float back=h-3-run*5+run*Sin(2*stride-.5f)*2;
 float tip=h-1-(23-k)*.48f;
 float gather=Smooth((9-kneeH)/9);
 var st=g.Save();g.TranslateTransform(0,hip);
 using(var path=new GraphicsPath()){
  path.AddBezier(-12,-5,-16,10,left+7,back-7,left,back);
  path.AddBezier(left,back,left+10,h+4,front-13,h+3,front+1,tip);
  path.AddBezier(front+1,tip,front+2,tip-3,front,k+4,front-1,k+2);
  path.AddBezier(front-1,k+2,front-5,k-2-5*gather,16,-3-3*gather,10,-5);
  path.AddBezier(10,-5,4,-4,-6,-4,-12,-5);
  Inked(path,0xd4a5aa,cocoa,.93f);
  g.SetClip(path,CombineMode.Intersect);
  Poly(BGC(0xa16978,175),-10,-1,left+2,h+5,left+16,h+5,-5,-1);
  Poly(BGC(0xffdfd7,116),7,-2,front-10,h+5,front-2,h+3,10,-2);
  Poly(BGC(0xaa687d,103),0,-4,5,h+5,1,h+5,-2,-4);
  Poly(BGC(0xfce0ce,120),-5,-4,left+13,h+5,left+18,h+5,-4,-4);
  Stroke(-1,-1,-4-run*5,h-4,.85f,BGC(0xb5808b));
  Stroke(5,-1,front-12,h-2,.56f,BGC(0xa96c79));
  using(var pn=new Pen(BGC(0xaa7480),.73f))g.DrawBezier(pn,left,back-4,left+10,h,front-13,h-1,front+1,tip-4);
 }
 Wash("-12 -7 c -4 -6 5 -6 11 -7 l 11 -3 c 6 -2 -4 -2 -12 -3 z",0xb47a85,cocoa,.83f);
 Nib("-9 -5 l 7 -5",0xefbdba,.67f);Nib("8 -3 l 9 -1",0x8d5868,.66f);
 g.Restore(st);
}
void Actor(string id,float p,float bottom,int facing,float run,float stride,float air,float vertical,float squash,float handX,float handY){
 bool boy=id=="m",joined=handX>-990,home=scene<=3||scene==11;
 // Contact -> shoulders recoil -> protect the chest -> recover. Keep the support
 // feet and the partners' shared hand target in their world-space positions.
 bool vulnerable=(Run||Fight)&&(boy||Duo&&(joined||WindLoose));
 float u=vulnerable?Sat(1-hurt/.56f):1;
 float start=1-Smooth(u/.42f);
 float rear=(.63f+.37f*Smooth(u/.12f))*start;
 float curl=Smooth((u-.11f)/.31f)*(1-Smooth((u-.48f)/.52f));
 float brace=Math.Min(1,start+.93f*curl);
 float oldLight=hitLight;
 hitLight=vulnerable?Math.Max(.56f*(1-Smooth(u/.23f)),.29f*HurtPulse()):0;
 var st=g.Save();float size=home?1.31f:1;
 g.TranslateTransform(p,bottom);g.ScaleTransform(size*facing,size);
 float stop=vulnerable?brake:0;
 float tired=boy&&scene==6?1:vulnerable&&hp==1?.69f:0;
 float bob=Sin(time*(2.74f+tired*2.23f)+(boy?0:1.5f));
 float breath=bob*(1+tired*.57f);
 float breeze=Run||Fight?2.9f*Sin(time*3.5f)+1.55f*Sin(time*6.1f):Sin(time*2.2f);
 float hx=(handX-p)*facing/size,hy=(handY-bottom)/size;
 float turn=Sin(2*(stride-.88f)+1.570796f);
 float hip=(boy?-55:-52)+squash*7+run*(1-air)*(1.95f+2.95f*turn)+air*.5f;
 hip-=3.5f*(1-air)*(1-run);
 hip+=stop*3f;hip+=Math.Min(7.6f,3.2f*rear+7.5f*curl)*(1-.55f*air);
 float lean=boy?run*10+air*2+3*squash:-2.1f+run*8.5f+air*1.3f+1.9f*squash;
 lean=Mix(lean,0,brace*.79f)+(joined?.72f:1)*(-20*rear+14.5f*curl);
 lean+=tired*3.8f-stop*7.5f;
 float shoulderScale=1.035f-breath*.014f-.066f*brace;
 float faceX=(boy?-.6f:-1.55f)+lean*.635f,faceH=hip-(boy?39.1f:38.3f)*shoulderScale;
 if(!boy){var h=g.Save();g.TranslateTransform(faceX,0);Ringlet(faceH,2.2f+13*rear-9*curl+run*28+5*Sin(stride*2-.9f)*run+air*8+2*bob+breeze-10*stop);g.Restore(h);}
 float swing=Sin(stride-.88f+1.570796f);

 float armY=hip-2.2f*brace-(boy?31.25f:30.9f)+breath*.52f,front=lean*.53f;
 bool far=joined&&hx>0;
 float fS=front+(boy?8:7.8f),nS=front-(boy?10:10.35f);
 if(joined){if(far)fS+=2;else nS+=2;}
 // Lean with the shared point before the arm meets its reach limit. Both bones keep their measured length.
 if(joined){
  float sx0=far?fS:nS,sy0=armY+(far?1:2),dx0=hx-sx0,dy0=hy-sy0;
  float d0=ACDist(dx0,dy0),max=boy?40.51f:39.1f;
  if(d0>max){float shift=Math.Min(d0-max,3.9f)/d0;
    if(far)fS+=shift*dx0;else nS+=shift*dx0;
    armY+=shift*dy0;}
 }
 float freeX=stop*6+Mix(2,26*swing,run),freeY=Mix(boy?39:38,23-8*swing,run);
 float nearX=stop*11+Mix(-2,-26*swing,run),nearY=Mix(boy?39:38,23+8*swing,run);
 float outerX=Mix(Mix(freeX,29,air),17+9*rear,brace);
 float outerY=Mix(Mix(freeY,5,air),1+12*rear,brace);
 float guardX=Mix(Mix(nearX,-29,air),20+5*rear,brace);
 float guardY=Mix(Mix(nearY,18,air),6+9*rear,brace);
 if(joined&&hugTime>0&&scene==9){
  float hug=Sin(3.14159f*Sat(hugTime/.62f));
  guardX=Mix(guardX,boy?33:27,hug);guardY=Mix(guardY,boy?6:15,hug);
 }
 Sleeve(boy,false,fS,armY+1,far?hx:fS+outerX,far?hy:armY+1+outerY,-1);
 var ka=Leg(boy,false,hip,stride+3.14159265f,run,air,vertical);
 var kb=Leg(boy,true,hip,stride,run,air,vertical);
 var body=g.Save();g.TranslateTransform(0,hip);g.RotateTransform(lean);g.ScaleTransform(1,shoulderScale);
 Outfit(boy,run,stride,air);g.Restore(body);
 if(!boy)ACSkirt(hip,run,stride,air,ka,kb);
 Sleeve(boy,true,nS,armY+2,joined&&!far?hx:nS+guardX,joined&&!far?hy:armY+2+guardY,-1);
 var head=g.Save();g.TranslateTransform(faceX,faceH);g.ScaleTransform(boy?.852f:.872f,boy?.88f:.89f);g.RotateTransform(-10*rear+13*curl+lean*.32f+breath*.76f+stop*4+tired*5.5f+(boy?0:-2));
 Face(boy,u<.62f?-2:u<.88f||scene>=3&&scene<8||scene>=10&&!CompleteBook||panicTime>0?-1:0);g.Restore(head);g.Restore(st);hitLight=oldLight;
}
void Portrait(bool boy){
 var st=g.Save();using(var circle=new GraphicsPath()){
  circle.AddEllipse(68,406,103,103);g.SetClip(circle,CombineMode.Intersect);Rect(64,401,117,116,BGC(0xf0c9a3));
  g.TranslateTransform(118,479);g.ScaleTransform(1.85f,1.85f);
  if(!boy)Ringlet(0,8);
  var sh=g.Save();g.TranslateTransform(boy?0:1.5f,boy?39.1f:38.3f);Outfit(boy,0,0,0);g.Restore(sh);
  g.ScaleTransform(.91f,.92f);Face(boy,scene>=10&&!CompleteBook?-1:scene==11?2:scene==1?(task==0&&!photo?-1:0):scene<9?-1:0);}
 g.Restore(st);
}
}

