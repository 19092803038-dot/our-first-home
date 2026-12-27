using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Love{
 // Local skin/cloth illumination. This only applies inside Actor, never to portraits.
 float hitLight;
 int ImpactTint(int rgb){
   if(hitLight<=0||rgb<0)return rgb;
   float level=hitLight;
   int r=rgb>>16,gg=(rgb>>8)&255,b=rgb&255;
   return ((r+(int)((255-r)*level))<<16)|((gg+(int)((218-gg)*level))<<8)|(b+(int)((176-b)*level));}
 float HurtPulse(){
   if(inv<=0)return 0;
   float roll=.5f+.5f*Sin(inv*28.2f);
   return roll*roll*Sat(inv*8);}
 void HurtFlare(float gx,float gy){
   if(!(Run||Fight)||hurt<=0&&inv<=0)return;
   var root=g.Save();g.TranslateTransform(gx,gy);
   // Short, hand-inked brush strokes trace invulnerability without hiding the sprite.
   float blink=HurtPulse()*(hurt>.33f?.3f:1);
   float wide=Duo?61:36;
   if(blink>.01f){
     for(int i=-1;i<=1;i+=2){
       var curve=g.Save();g.ScaleTransform(i,1);
       using(var pen=new Pen(BGC(0xffdeb2,(int)(181*blink)),2.1f)){
         pen.StartCap=pen.EndCap=LineCap.Round;
         g.DrawBezier(pen,wide-1,-97,wide+11,-77,wide+10,-55,wide,-36);
         pen.Width=1;
         g.DrawBezier(pen,wide+8,-71,wide+10,-62,wide+8,-55,wide+6,-50);}
       Star(wide-2,-32+Sin(inv*9+i)*10,3.8f,BGC(0xffebc0,(int)(241*blink)));
       g.Restore(curve);}
   }
   if(hurt>0){
     float q=Sat(1-hurt/.56f),f=1-Smooth(q/.36f);
     // One radial flash and tapered impact streaks. Keep the face readable.
     if(f>.004f){
       float span=Duo?54:32;
       for(int i=0;i<3;i++)Dot(0,-66,(span+14+i*7)*(1+q*.84f),31+i*8,BGC(0xffdb8a,(int)(f*(30-i*6))));
       for(int i=0;i<10;i++){
         float ang=i*.6283185f+.12f,dx=Sin(ang),dy=Sin(ang+1.5708f);
         if(dy<-.66f)continue;
         float p=span+q*89,r=31+q*67;
         float left=dx*p,top=-66+dy*r;
         float reach=9+(i%4)*4+f*7;
         Poly(BGC(i%3==0?0xff7560:0xfff4cb,(int)(233*f)),left+dy*2,top-dx*2,left+dx*reach,top+dy*reach,left-dy*2,top+dx*2);}
     }
     // Single heart fractures along a shared lightning-bolt seam.
     float split=Sat((q-.14f)/.86f),spread=1-(1-split)*(1-split);
     float pop=.87f+.29f*Sin(3.14159f*Sat(q/.34f))-.3f*Smooth((q-.52f)/.48f);
     float fall=-148-90*q+58*q*q;
     int alpha=(int)(255*(1-Smooth((q-.57f)/.43f)));
     for(int side=-1;side<=1;side+=2){
       var half=g.Save();g.TranslateTransform(side*(2*spread+26*split),fall+side*4*spread);
       g.RotateTransform((side*44-5)*split);
       g.ScaleTransform(pop,pop);
       string shape=side<0?"0 -7 c -7 -18 -19 -10 -15 -1 c -14 4 -5 9 0 13 l 3 3 l -2 1 l 2 -3 z":
                               "0 -7 c 7 -18 19 -11 15 -1 c 13 4 6 9 0 13 l 3 3 l -2 1 l 2 -3 z";
       Wash(shape,side<0?0xe13f53:0xf15f61,0x69313d,3.1f,alpha);
       Wash(shape,-1,0xffebcc,1.45f,alpha);
       if(side<0)Nib("-12 -4 c -12 -7 -9 -10 -6 -9",0xffbca6,1.2f,alpha);
       else Nib("5 -9 c 9 -12 11 -8 12 -7",0xffc3ac,1.6f,alpha);
       g.Restore(half);}
     if(split>0){
       for(int i=0;i<7;i++){
         float angle=i*.8976f+.73f;
         float z=(9+spread*(29+7*(i%4)));
         float dx=Sin(angle)*z,dy=fall+Sin(angle+1.57f)*z*.57f+split*split*12;
         float size=(2.4f+i%3)*Sin(split*3.14159f);
         if(i%2==0)Star(dx,dy,size,BGC(0xffdb91,alpha));
         else{var shard=g.Save();g.TranslateTransform(dx,dy);g.RotateTransform(i*55+split*149);
           Poly(BGC(0xf37d78,alpha),-size,-size*.7f,0,-size,1.32f*size,-.6f*size,-size*.33f,1.3f*size);
           g.Restore(shard);}
       }
     }
   }
   g.Restore(root);}
}

