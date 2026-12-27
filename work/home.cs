using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Love {
  // Interior. Ink, gouache and coloured-pencil edges are constructed in screen space.
  Random hm;
  float HM(float n=1){return (float)(hm.NextDouble()-.5)*2*n;}
  const int HMink=0x553939,HMwash=0xffedbd;
  void HML(float p,float q,float x,float y,float width=1,int c=HMink,int alpha=156){
    float r=(float)Math.Sqrt((x-p)*(x-p)+(y-q)*(y-q));
    BGU(c,alpha,width,p+HM(.35f),q+HM(.4f),p*.7f+x*.3f+HM(r*.006f),q*.7f+y*.3f+HM(r*.006f),x*.8f+p*.2f+HM(.6f),y*.8f+q*.2f+HM(.6f),x+HM(.4f),y+HM(.45f));
  }
  // Irregular closed silhouettes
  void HMF(int color,int line,float w,params float[] pts){
    var points=BGPts(pts);
    using(var path=new GraphicsPath()){
      path.AddClosedCurve(points,.42f);
      using(var b=new SolidBrush(BGC(color)))g.FillPath(b,path);
      using(var p=new Pen(BGC(line,194),w))g.DrawPath(p,path);}
  }
  void HMSoft(float x,float y,float w,float h,int c,int a=10){
    for(int i=1;i<=16;i++)BGE(x,y,w*i/16,h*i/16,c,a);}
  void HMBlock(float x,float y,float w,float h,int c,int end,float rad=3,float ink=1.1f){
    float k=Math.Min(rad,Math.Min(w,h)/3);using(var brush=new LinearGradientBrush(new RectangleF(x-1,y-3,w+2,h+6),BGC(c),BGC(end),90))
    using(var p=new GraphicsPath()){
      
      p.AddArc(x,y,k*2,k*2,180,90); p.AddArc(x+w-k*2,y,k*2,k*2,270,90);
      p.AddArc(x+w-k*2,y+h-k*2,k*2,k*2,0,90);p.AddArc(x,y+h-k*2,k*2,k*2,90,90);
      p.CloseFigure();g.FillPath(brush,p);
      using(var pn=new Pen(BGC(HMink,144),ink))g.DrawPath(pn,p);}
    HML(x+k,y+1,x+w-k,y+1,.94f,0xffefd0,128);
    HML(x+1,y+k,x+1,y+h-k,.77f,0xffe1a9,97);
    HML(x+w-k,y+h+1,x+k,y+h+1,.87f,HMink,104);
  }
  void HMBook(float x,float y,float w,float h,int c){
    HMBlock(x,y-h,w,h,c,0x906354,1,.55f);
    HML(x,y-h+4,x+w,y-h+4,1.3f,0xffd79d);
    HML(x+.5f,y-5,x+w-.5f,y-5,.8f,0xffd79d);
    HML(x+w*.5f,y-h+8,x+w*.5f,y-h+12,1,0xffdec5,180);}
  void HMLamp(float x,float y, float scale){
    var st=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
    HML(0,6,0,-240,2.5f);HML(1,6,1,-240,1.1f,0xffdfb1);
    HMBlock(-5,-10,10,16,0x72473b,0x87544d);
    BGE(0,27,14,11,0xffe8a9);
    HMF(0xb27554,HMink,1.2f,-34,23,-27,14,-14,4,-7,2,0,-1,20,5,32,16,38,23,21,26,-13,26);
    BGQ(0xffdc97,182,-32,22,-27,14,-18,6,-6,4,-19,12,-14,22,-17,22);
    BGE(2,24,36,3.3f,0x774a3d);BGE(1,24,34,2.6f,0xffdb8d);BGE(1,27,11,9,0xfffac4);
    HMSoft(1,31,76,55,0xffdb77,11);g.Restore(st);}
  void HMPlant(float x,float y,float scale,int type=0){
    var st=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(scale,scale);
    HMSoft(-5,1,44,7,0x683c38,18);
    for(int i=0;i<7;i++){
      float dx=(i%2==0?-1:1)*(HM(7)+i*6+2),dy=-124+11*i+HM(8);
      float c=dx*.67f;
      BGU(0x4a5a40,211,1.6f,HM(7),-27,-5,-67,c,dy+7,dx,dy);
      for(int k=0;k<4;k++){
        float t0=k*.13f;
        var ss=g.Save();g.TranslateTransform(dx*(1-t0),dy+(-29-dy)*t0);
        g.RotateTransform(k==0?HM(24):((i+k)%2==0?1:-1)* (69+k*12+HM(18)));
        float f=.72f+HM(.24f);g.ScaleTransform(f,f);
        HMF(i%2==0?0x818e5b:0x5d775a,0x394e40,.8f,0,1,-10,-14,-7,-28,4,-39,11,-21,8,-10);
        BGQ(i%3==0?0xd6c46b:0xbad87d,135,0,0,-11,-10,-17,-22,4,-39,1,-23,-3,-15,0,0);
        BGU(0xe4cb7d,166,.9f,0,0,-3,-16,2,-26,3,-32);
        if(type==1&&k==0){for(int m=0;m<5;m++)BGE(4+7*BGSin(m*1.257f),-37+7*BGSin(m*1.257f+1.571f),5,5,i%2==1?0xffc6ae:0xffeccb);BGE(4,-37,4,4,0xffaa55);}
        g.Restore(ss);}}
    HMF(type==1?0xe1b99c:0xbb7552,HMink,1.2f,-24,-33,-19,-3,-12,0,16,0,20,-4,24,-33);
    BGQ(0x794343,115,-22,-32,-17,-14,-21,-2,15,-4,20,-4,23,-29,23,-30);
    HML(-15,-24,-12,-6,2,0xffdfaf);
    HMBlock(-26,-36,52,7,0xf4c78d,0xca8059,2,.8f);g.Restore(st);}
  void HMWall(bool dusk){
    BGB(0,405,0xb48776,0xf7d8b0);
    HMSoft(452,212,729,340,0xffe5be,15);
    HMSoft(924,64,338,263,0x93645a,8);
    for(int i=0;i<128;i++){
      float px=501+HM(502),py=201+HM(230);
      BGE(px,py,19+HM(17),4+HM(3),i%2==0?0xffedc4:0xa46952,8);}
    HMBlock(-4,-14,1010,32,0x795349,0xad7359);HMBlock(-3,18,1008,5,0xe3b28c,0xb98968,1);
    BGP(0x75483d,53,0,22,1000,22,1000,36,0,48);
    HML(110,24,886,24,1.4f,HMink,55);
    HMBlock(0,364,1000,18,0xb47f66,0x825040,1);
    // Wide wooden planks, irregular grain, long reflected window light
    BGB(380,180,0x8d5648,0xdfa576);HMSoft(514,461,522,150,0xfaba7c,10);
    for(int i=0;i<8;i++){
      float top=380+12*i+2*i*i,bottom=380+12*(i+1)+2*(i+1)*(i+1);
      float w=145+30*i;
      for(int j=-2;j<9;j++){
        float left=w*(j+(i%3)*.37f),x0=left+(left-457)*.138f;
        BGP(i*j%3==0?0x794736:0xffcd91,33,left,top,left+w,top,x0+w*1.138f,bottom,x0,bottom);
        HML(left,top,x0,bottom,1.1f);HML(left+2,top+1,x0+1,bottom-1,.9f,HMwash,90);
        for(int k=0;k<7;k++){float yy=top+2+(bottom-top-3)*(1+HM())*.5f,l=left+w*.44f+HM(w*.33f);
          HML(l,yy,l+w*(.13f+HM(.1f)),yy+HM(.8f),.7f,i%2==0?HMink:HMwash,60);}}
      HML(-5,top,1006,top,1.25f);HML(-6,top+1.4f,1004,top+1.4f,1,HMwash,97);}
    BGP(0xffdf9d,155,227,381,575,381,827,560,118,560);
    for(int i=0;i<4;i++)BGP(0x7a443e,86,250+i*102,381,254+i*102,381,200+i*184,560,189+i*184,560);
    BGP(0x734036,89,202,425,633,425,643,431,198,430);
    // handwoven rug with knotted ends
    BGP(0x673d37,114,232,406,701,405,833,505,109,505);
    HMF(0xd7a47e,0x9a674d,1.5f,236,406,484,406,703,406,831,501,473,503,118,501);
    for(int k=0;k<18;k++){
      float y=412+k*4.8f,offset=k*6.3f;
      HML(240-offset,y,698+offset,y,k%3==0?2:.7f,k%4==0?0x945444:0xffdb99,88);
      HML(223-offset,y,211-offset+HM(5),y+1,1.6f,0xffdcaa);
      HML(715+offset,y,727+offset+HM(5),y+1,1.6f,0xffdcaa);}
    BGP(0xb55847,148,248,409,702,409,811,496,136,496);BGP(0xffe4ac,216,258,413,689,413,786,490,165,490);
    for(int r=0;r<4;r++)for(int i=0;i<20;i++){
      float l=255-r*20+i*(22+r*2),y=424+r*17;
      BGP((i+r)%2==0?0xd5967d:0xad9875,96,l-8,y,l,y-5,l+8,y,l,y+6);
    }}
  void HMDrape(float x,int dir){
    var st=g.Save();g.TranslateTransform(x,45);g.ScaleTransform(dir,1);
    BGQ(0x6e4848,78,-23,8,-47,145,-23,197,-36,315,-25,331,40,339,55,322,16,190,76,125,99,8);
    // Billowing inner voile is in LivingScene().
    
    for(int i=0;i<7;i++){
      float a=i*15-19,b=i*6-11,d=-25+i*10;
      BGQ(i%2==0?0xd7987d:0xe2ab8b,255,a,6,a+HM(12),122,b+3,151,b,190,b-1,224,d+13,258,d,319,d+8,323+HM(7),d+17,323+HM(8),d+21,319,d+21,247,b+12,211,b+12,188,b+15,153,a+31,111,a+24,6);
      BGU(0x955949,141,1.3f,a,6,a-1,115,b+3,151,b,188,b-1,224,d+13,258,d,319);
      BGU(0xffe9c3,154,3,a+10,6,a+10,115,b+8,159,b+7,188,b+3,224,d+20,254,d+11,319);
      BGU(0xb47763,146,1,d,319,d+6,324,d+12,316,d+18,321);
      BGO(a+10,1,4,0x935949,246,1.8f);}
    BGP(0xd18c73,119,24,138,6,184,35,177);
    HMF(0x9c5e53,0x74483e,1,-13,178,36,183,34,194,-16,186);
    HML(-10,182,36,188,1.4f,0xf2bf81);
    BGU(0x965844,192,1.8f,22,188,33,217,21,223,35,233);
    BGP(0xc4845a,255,35,230,42,247,30,247);
    g.Restore(st);}
  void HMWindow(bool dusk){
    HMBlock(215,45,386,339,0x905f52,0x805344,1);
    HMBlock(226,57,363,318,0xe0bda0,0xab7958);
    var clip=g.Save();g.SetClip(new Rectangle(232,62,350,307),CombineMode.Intersect);
    BGB(61,158,dusk?0xc9868d:0x9fcbd4,dusk?0xffb885:0xffe9c6,230,360);
    BGB(216,156,dusk?0xffb988:0xffe6c4,dusk?0xffd590:0xffffd8,230,360);
    for(int i=0;i<22;i++){
      float xx=416+HM(210),yy=168+HM(67);
      BGQ(0xfff1d0,114,xx-60,yy,xx+14,yy-3,xx-29,yy-16,xx+6,yy-12,xx+10,yy-24,xx+31,yy-14,xx+37,yy-6,xx+50,yy-13,xx+64,yy,xx+96,yy);
      HML(xx-24,yy+3,xx+36,yy+3,1.5f,0xffefd1,150);}
    float sunY=dusk?233:145;
    BGE(465,sunY,26,26,0xffffdf);HMSoft(465,sunY,121,112,0xffefae,10);
    for(int i=0;i<2;i++){
      int city=i==1?(dusk?0xb47775:0xbb9c92):(dusk?0xdc8b72:0xe0b59c);
      for(float l=222;l<602;){
        float w=35+HM(15),h=257+i*55+HM(39);
        BGR(l,h,w,160,city);BGR(l+w*.84f,h,w*.16f,163,0x65475e,56);
        BGR(l+7,h-6,15,6,city);HML(l+9,h-6,l+9,h-19,1,city);
        HML(l,h,l+w,h,1.2f,0xffefbb,155);
        for(float x=l+3;x<l+w-8;x+=8)for(int k=0;k<5;k++)BGR(x,h+8+k*11,4,6,HM(1)>.35f?0xffebad:0x935e6c,159);
        l+=w-1;}}
    BGR(227,175,370,199,0xffdda1,60);HMSoft(456,296,193,152,0xffebae,14);
    for(int i=0;i<16;i++){
      float xx=215+i*25;
      HML(xx,292,xx,380,2.7f,0x845c54,180);}
    HML(210,289,605,289,5.4f,0x795148,191);HML(210,287,605,287,1.3f,0xffe0b7);
    g.Restore(clip);
    HMBlock(228,112,355,5,0x93624d,0xd0986b,1,.6f);
    for(int i=0;i<3;i++){float l=308+96*i;HMBlock(l,57,i==1?12:6,316,0xb77f61,0xf9c393,1,.8f);HML(l+1,62,l+1,370,2.3f,0xffedaa,221);}
    HMBlock(211,369,400,12,0xc58c66,0x795045,1);
    HMBlock(180,40,459,6,0x906152,0x633e34,2);
    BGE(178,43,7,7,0x805343);BGE(642,43,7,7,0x805343);
    HMDrape(218,1);HMDrape(596,-1);
    HMSoft(425,226,226,211,0xffe0a5,7);}
  void HMSofa(){
    HMSoft(185,393,215,23,0x4e2f30,27);BGP(0x77443a,78,64,371,332,370,319,395,-14,404);
    for(int i=0;i<2;i++){
      float l=98+i*203;HMBlock(l,373,10,22,0x71483a,0x513735);}
    HMBlock(70,311,270,70,0xab6153,0x76443f,11);
    for(int i=0;i<2;i++){
      var st=g.Save();g.TranslateTransform(89+i*116,278);
      HMF(0xc87a61,HMink,1.5f,-2,4,17,-2,85,-2,111,1,115,12,114,72,8,72);
      BGQ(0xea9b7b,193,4,2,27,5,69,-7,105,3,112,18,105,53,100,64,63,71,11,62,4,59);
      BGU(0xffcf97,186,2,7,3,28,-1,73,-1,107,4);
      BGU(0x85443b,154,1.4f,4,57,38,65,83,52,111,60);
      BGU(0x95503f,142,1,108,5,91,12,110,42,102,45);
      HMF(0xdb8d6a,HMink,1,-1,63,13,60,98,61,112,64,115,81,103,85,6,84,-2,77);
      BGU(0x96513b,180,1.2f,0,78,33,82,84,77,113,78);
      HML(12,63,95,63,1,0xffd79a);
      for(int j=0;j<7;j++)HML(11+j*12,65+HM(2),13+j*12,72+HM(2),.66f,HMink,78);
      g.Restore(st);}
    for(int i=0;i<2;i++){
      var st=g.Save();g.TranslateTransform(74+i*255,318);
      HMF(0xab6451,HMink,1.3f,-13,4,-7,-3,15,-2,18,12,17,52,11,61,-12,58,-16,49);
      BGU(0xf6b77b,235,2,-13,8,-15,-5,12,-3,15,6);
      BGU(0x7a4540,151,1,-12,9,-13,17,-5,42,-11,55);
      HML(13,8,12,53,1.2f,0xe8a071);g.Restore(st);}
    for(int i=0;i<2;i++){
      var st=g.Save();g.TranslateTransform(126+i*145,314);g.RotateTransform(i==0?11:-13);
      HMSoft(-4,21,41,10,0x6a3632,19);
      HMF(i==0?0xffd3a1:0x889a7a,0x7d5143,1.1f,-27,-26,-4,-23,26,-28,25,1,28,24,-2,22,-28,26,-24,5);
      BGQ(0x72444a,51,-26,-23,-22,-1,-23,15,25,20,-6,24,-17,21,-28,26);
      for(int j=0;j<4;j++){
        HML(-20,-14+j*9,20,-14+j*9,1.2f,0xffebc7,174);
        HML(-14+j*9,-19,-14+j*9,20,1,0xffebc7,131);}
      BGU(0xffedc1,173,2,-23,-24,-3,-17,8,-24,23,-25);g.Restore(st);}
    HMF(0xecc696,0x7b5542,1,177,332,212,333,219,352,212,376,184,376,173,348,158,340);
    for(int j=0;j<6;j++){float p=166+7*j;BGU(0xb88064,179,1,p,337,p+14,352,p+3,365,p+16,379);}
    for(int i=0;i<12;i++)HML(182+i*2.7f,375,184+i*2.7f,379+HM(3),1,0xf2d39c);
  }
  void HMDecor(){
    // Picture rail, wedding photograph and shelf
    BGP(0x6d4c45,64,58,104,163,101,170,229,56,223);
    HML(85,116,121,78,1);HML(121,78,157,119,1);BGE(121,78,3,3,HMink);
    var st=g.Save();g.TranslateTransform(121,159);g.RotateTransform(-2);
    HMBlock(-48,-59,96,118,0x965d43,0x654039,1);HMBlock(-43,-54,86,108,0xffdfb8,0xeecfa9,1);
    g.DrawImage(a,new Rectangle(-36,-47,72,94),new Rectangle(1174,570,318,418),GraphicsUnit.Pixel);
    BGR(-36,-47,72,94,0xd69872,47);
    BGP(0xffefd6,73,-31,-47,-6,-47,36,13,36,42);
    HML(-36,47,35,47,1);g.Restore(st);
    HMBlock(-30,299,101,86,0x98614a,0x75433c,1);HMBlock(-10,311,71,62,0x633f39,0x4f3838,2);
    for(int i=0;i<6;i++)HMBook(2+i*9,372,9,46+HM(9),i%2==0?0x889675:0xe5b787);
    HMBlock(-4,295,81,7,0xd7966b,0x976348,2);HMPlant(29,295,.83f);
    // Pens, stationery and trailing plant on the ledge
    BGP(0x66483f,41,623,196,778,196,788,219,640,216);
    HML(655,194,655,220,4,0x86513f);HML(655,211,679,192,3,0x86513f);
    HML(750,194,750,220,4,0x86513f);HML(750,211,765,193,3,0x86513f);
    HMBlock(621,185,156,12,0xb97b54,0x7a453d,1);
    for(int i=0;i<7;i++)HMBook(671+i*9,185,9,37+HM(10),i%3==0?0x788b7a:i%3==1?0xd99b69:0xf0ce9a);
    HMPlant(646,185,.59f,1);HMPlant(754,185,.48f);
    BGU(0x59664c,189,1.6f,638,155,594,161,626,227,602,232);
    for(int i=0;i<8;i++){
      float u=613+HM(6),v=168+i*8;
      HMF(i%2==0?0x657c5c:0x8b9a68,0x546747,.7f,u,v,u+5,v+1,u+3,v+7,u-2,v+10,u-5,v+4);}
    // Standing lamp
    
    
    BGE(692,99,29,29,0x8c5a48);BGE(692,99,25,25,0xffddab);
    for(int i=0;i<12;i++)BGE(692+BGSin(i*.5236f)*21,99+BGSin(i*.5236f+1.571f)*21,1.5f,1.5f,0x835343);
    // Minute, hour and second hands are part of the moving layer.
  }
  void HMKitchen(){
    HMBlock(794,52,215,114,0x99674f,0x6a4543,2);
    for(int i=0;i<3;i++){
      float l=798+i*70;
      HMBlock(l,57,66,103,0xc3855c,0x9a6048,1);
      HMBlock(l+5,63,56,88,0xa26950,0xc48760,2);
      for(int j=0;j<6;j++)HML(l+10+HM(6)+j*8,64,l+13+HM(4)+j*8,137+HM(10),.65f,0x694039,70);
      BGE(l+53,146,3,3,0x482d28);BGE(l+54,145,2,2,0xffd18d);}
    BGP(0x764741,75,795,165,1000,165,1000,209,831,208);
    BGR(798,215,202,90,0xe7cfb1);
    for(int i=0;i<5;i++){
      HML(798,215+i*16,1000,215+i*16,.8f,0x936951);
      for(int j=0;j<7;j++){
        float l=798+j*34+i%2*17;
        HML(l,215+i*16,l,230+i*16,.7f,0x9f7256);
        HML(l+2,216+i*16,l+32,216+i*16,.8f,0xffedc1);}}
    HMBlock(790,293,178,90,0x915846,0x73443d,1);
    for(int i=0;i<2;i++){
      float l=794+i*73;
      HMBlock(l,298,68,75,0xd49973,0x985c48,1);HMBlock(l+6,317,56,51,0xb27657,0xb87759,1);
      HML(l+17,305,l+51,305,3);HML(l+17,304,l+48,304,1.1f,0xe3b787);}
    HMBlock(785,285,178,9,0xffdfae,0xad7154,1);
    HMBlock(793,280,64,5,0x775955,0x44373b);
    BGU(0x73514e,254,5,809,281,798,236,833,236,826,255);
    BGU(0xffe4b4,246,1.4f,809,278,799,237,830,240,826,255);
    HML(810,265,817,260,3);
    // two mugs
    for(int i=0;i<2;i++){
      var st=g.Save();g.TranslateTransform(866+i*24,284);
      BGO(9,-9,6,HMink,190,3);BGO(9,-9,6,0xffd598,255,1.6f);
      HMBlock(-9,-19,18,19,i==0?0xf5bc8b:0xc4d8b2,i==0?0xb96345:0x779688,4,.9f);
      BGE(0,-18,8,2.2f,0x814a38);BGE(-2,-9,1.4f,1.4f,0xffdeac);
      g.Restore(st);}
    // Fridge with family notes
    HMSoft(955,387,89,9,0x573032,25);
    HMBlock(913,186,93,202,0xe7d0b6,0xad8c79,7);
    HMBlock(908,185,90,70,0xffe7ca,0xd9bb9e,8);
    HMBlock(908,257,90,126,0xf2dcc1,0xcab199,6);
    HMBlock(916,230,4,19,0xa7846f,0x765347,2,.8f);
    HMBlock(916,266,4,24,0xb28e74,0x755349,2,.8f);
    for(int i=0;i<2;i++){
      var st=g.Save();g.TranslateTransform(942+i*25,210+i*60);g.RotateTransform(i==0?8:-11);
      HMBlock(-10,0,20,24,0xffebc5,0xeac799,1,.4f);
      for(int k=0;k<3;k++)HML(-6,7+4*k,6,7+4*k,.7f);
      BGE(0,0,3,3,i==0?0xbd5b53:0x748673);
      g.Restore(st);}
  }
  void NewHome(bool dusk){
    hm=new Random(612);HMWall(dusk);HMWindow(dusk);HMDecor();HMKitchen();HMSofa();
    HMPlant(40,407,.71f,1);HMPlant(558,391,1.12f);HMPlant(888,405,.65f,1);
    HMLamp(391,111,.91f);HMLamp(770,80,.57f);
    // rim light and colour grade
    BGP(0xfff6c4,22,263,49,347,48,510,429,393,433);
    BGP(0xffefaf,28,443,70,522,63,866,452,685,457);
    BGP(0xffdaac,21,393,53,410,63,663,425,601,411);
    for(int i=0;i<250;i++){
      float x=514+HM(430),y=402+HM(98);
      HML(x,y,x+8+HM(6),y+HM(.5f),.6f,i%3==0?0xffecc4:0x7a4c33,68);}
    HMSoft(412,264,296,225,0xffdda2,5);
    for(int i=0;i<18;i++){
      BGR(0,0,1000,i*2,0x3b2434,3);BGR(0,0,i*5,560,0x472a36,3);BGR(1000-i*5,0,i*5,560,0x452638,3);}
    if(dusk){
      BGR(0,0,1000,560,0x572743,73);
      HMSoft(412,252,416,365,0xff812c,5);HMSoft(433,236,187,150,0xffedaa,6);
      HMSoft(391,143,89,117,0xffcc6b,8);HMSoft(777,84,90,95,0xffcf6b,8);
      BGP(0xffbe7d,43,296,182,529,178,938,560,481,560);
      BGP(0x632539,59,0,392,331,392,513,560,0,560);}
  }
}



