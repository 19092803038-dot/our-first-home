using System;
using System.Drawing;
using System.Drawing.Drawing2D;
partial class Love{
  float LivingChase{get{
    if((scene!=4&&scene!=5)||pursuitAge<=0)return 0;
    return Smooth(pursuitAge/.42f)*(.21f+.79f*Smooth((363-(x-chase))/290))*(.38f+.62f*Math.Abs(Sin(time*5.4f)));}}
  // A tortoiseshell cat, asleep on their throw. Ears flick, paws stretch,
  // the tail curls, and it raises its head when someone walks past.
  void HouseCat(){
    var save=g.Save();g.TranslateTransform(195,338);
    float stretch=Smooth((Sin(time*.94f)-.57f)/.43f);
    float alert=Math.Max(.78f*Smooth((Sin(time*.77f-1.5f)-.5f)*2),Smooth((172-Math.Abs(x-195))/108));
    float breathe=Sin(time*3.24f),swing=Sin(time*2.34f);
    int fur=scene==11?0xd39366:0xf4ae65,edge=0x744339,bib=scene==11?0xffcf95:0xffead1;
    BGE(2,1,38,5,0x5c2d33,85);
    for(int i=0;i<2;i++){
      using(var p=new Pen(BGC(i==0?edge:fur),i==0?8:6)){
        p.StartCap=p.EndCap=LineCap.Round;
        g.DrawBezier(p,-19,-8,-43,-15+6*breathe,-24,7+swing*8,-44+6*swing,11+swing*8);}}
    BGL(-43+6*swing,11+swing*8,-41+6*swing,10+swing*8,5.6f,bib);
    var body=g.Save();g.ScaleTransform(1,1+.053f*breathe);
    Wash("-28 -9 c -29 -24 -7 -30 9 -20 c 21 -17 21 -4 19 -2 c 12 2 -9 1 -24 -1 c -28 -2 -28 -7 -28 -9 z",fur,edge,1.2f);
    Wash("-25 -6 c -10 -16 2 -6 9 -12 l 16 -3 c 6 1 -21 1 -25 -6 z",bib,-1);
    Wash("-25 -16 c -19 -24 -11 -24 -4 -23 c -6 -18 -13 -10 -25 -16 z",0xa2634c,-1);
    Nib("-12 -20 c -9 -19 -8 -18 -7 -16",0x814436,1.6f);
    g.Restore(body);
    for(int i=1;i>=0;i--){var paw=g.Save();g.TranslateTransform(19-i*9+7*stretch,1-i*1.5f);
      Wash("-5 -1 c -5 -7 7 -6 8 -3 c 12 3 -6 3 -5 -1 z",bib,edge,1);
      Nib("4 1 l 5 -1",0xa26c56);g.Restore(paw);}
    var head=g.Save();g.TranslateTransform(16+alert*2,-12-6*alert+.37f*breathe);g.RotateTransform(9-14*alert+2*swing);
    float flick=Smooth((Sin(time*3.6f)-.9f)*10);
    var ear=g.Save();g.TranslateTransform(-10,-6);g.RotateTransform(-17*flick);
    Wash("-2 4 l -5 -10 c -4 -11 0 -9 8 -3 z",fur,edge,1);
    Wash("0 0 l -3 -7 l 5 -2 z",0xe48b73,-1);g.Restore(ear);
    Wash("6 -8 l 13 -15 c 14 -13 14 -7 12 -2 l 7 -4 z",fur,edge,1);
    Wash("8 -8 l 12 -13 l 11 -5 z",0xe78471,-1);
    Wash("-13 -2 c -14 -12 10 -14 13 -4 c 18 9 -6 15 -12 6 c -14 4 -14 1 -13 -2 z",fur,edge,1);
    Wash("-12 2 c -5 7 -2 2 1 -5 c 4 1 5 5 13 2 c 12 11 -10 13 -12 2 z",bib,-1);
    for(int i=-1;i<=1;i+=2){
      float xx=i*6.5f;
      if(alert>.46f&&time%3.19f>.13f){BGE(xx,0,1.6f,2.8f*alert,0x492f36);BGE(xx-.5f,-1,.5f,.61f,0xffedc2);}
      else BGU(0x5f383a,255,1.24f,xx-2.6f,-.6f,xx-2,1.1f,xx+2,1.3f,xx+2.5f,-.6f);
      BGE(xx,2.8f,2,1,0xee816e,160);BGL(i*9,3,i*17,1,.8f,edge);BGL(i*9,4,i*17,5,.7f,edge);}
    BGP(0x945041,255,-1.7f,1,1.7f,1,0,2.9f);
    Nib("-3 3 c -2 5 -1 4 0 3 c 1 4 3 5 3 3",0x8d513d,.9f);
    g.Restore(head);g.Restore(save);}
  void HotCup(float p,float h,int group){
    for(int j=0;j<3;j++){
      float u=(time*.53f+j/3f+group*.37f)%1,phase=time*3.6f+group*2+j*.65f;
      float q=p+Sin(phase)*2+(j-1)*4+u*6;
      float v=h-u*42,len=15+10*u,curl=5*Sin(phase);
      int alpha=(int)(163*Sin(u*3.14159f));
      BGU(0xfff5d5,alpha/3,4,q,v,q-9-curl,v-len*.4f,q+9+curl,v-len*.7f,q+curl,v-len);
      BGU(0xfff9df,alpha,1.4f,q,v,q-9-curl,v-len*.4f,q+9+curl,v-len*.7f,q+curl,v-len);}}
  void Sheer(float p,int dir){
    var st=g.Save();g.TranslateTransform(p,45);g.ScaleTransform(dir,1);
    float a=time*1.71f+dir*.79f;float sway=9*Sin(a)+4*Sin(a*1.36f);
    if(scene==3)sway+=28*Sin(a*3.5f);
    // The veil is cut off by the foreground cushions and plant, so its edge
    // is free to move with the breeze without being painted over the furniture.
    int shade=scene==11?0xffd5b7:0xfffbe7;int alpha=scene==3?30:scene==11?61:105;
    float len=dir>0?220:177;
    BGQ(shade,alpha,83,7,74,99,50+sway*.5f,len-45,44+sway,len,78+sway,len-15,81+sway,len+16,116+sway,len-3,83+sway*.5f,len*.55f,115,92,109,6);
    for(int i=0;i<4;i++){
      float b=55+i*18+sway+4*Sin(a+i);
      BGU(shade,alpha+56,i==3?2.1f:1.3f,84+i*8,8,94+i*4,89,58+sway*.66f+i*14,len*.59f,b,len-2+6*Sin(a+i*.47f));}
    g.Restore(st);}
  float clockOrigin;
  int clockScene=-1;
  void LivingHome(){
    int period=scene==11?11:1;if(period!=clockScene){clockScene=period;clockOrigin=time;}
    // The story begins at 06:40 and returns at 18:40. Advance in real seconds.
    float elapsed=time-clockOrigin;
    float m=40+elapsed/60f,h=6+m/60f;
    int col=scene==3?0x3a2836:0x73423d;
    BGL(692,99,692+13*Sin(h*.523599f),99-13*Sin(h*.523599f+1.5708f),2.6f,col);
    BGL(692,99,692+18*Sin(m*.10472f),99-18*Sin(m*.10472f+1.5708f),1.85f,col);
    float sec=elapsed*.10472f;
    BGL(692-4*Sin(sec),99+4*Sin(sec+1.5708f),692+21*Sin(sec),99-21*Sin(sec+1.5708f),1,0xbd4546);
    BGE(692,99,2.3f,2.3f,col);BGE(692,99,1,1,0xffdaab);
    Sheer(218,1);Sheer(596,-1);
    if(scene==3)return;
    HouseCat();
    if(scene==1){HotCup(585,328,0);HotCup(task==2?614:689,328,1);}
    if(scene==11){HotCup(866,264,1);HotCup(890,264,0);}
    for(int i=0;i<27;i++){
      float lift=(time*(6+i%7)+i*79)%332;
      float xx=264+i*89%275+30*Sin(i+time*.4f)+lift*.085f,yy=403-lift;
      float f=Sat(Sin(i+time*.91f))*Sat(lift*.04f)*Sat((332-lift)*.044f);
      if(f>0){BGE(xx,yy,1.2f,1.16f,0xfff7da,(int)(215*f));BGE(xx,yy,3,3,0xffdc93,(int)(58*f));}}
    float light=.5f+.5f*Sin(time*.71f);
    BGP(0xfff6db,(int)(24*light),347,78,397,77,725,484,591,484);
    BGP(0xffcc84,(int)(14*light),301,78,320,78,545,463,498,463);}
  // Small animated details registered to the outlines of the cached buildings.
  void WindowLight(float px,float py,float scl,int side,int column,int row,float tick){
    float br=Smooth((Sin(time*.73f+tick)+.07f)*1.16f);
    if(br<=0)return;
    var sv=g.Save();g.TranslateTransform(px,py);g.ScaleTransform(scl*side,scl);
    float x=7+39*column,h=17+64*row-x*.09f;
    int warm=scene==4?0xffdc94:0xffac7f,a=(int)(139*br);
    BGP(warm,a,x+4,h+4,x+13,h+3,x+13,h+10,x+4,h+11);
    BGP(warm,a,x+15,h+3,x+25,h+1,x+25,h+8,x+15,h+9);
    BGP(warm,a,x+4,h+13,x+13,h+12,x+13,h+32,x+4,h+33);
    BGP(warm,a,x+15,h+12,x+25,h+10,x+25,h+31,x+15,h+32);
    BGE(x+15,h+15,24,24,warm,(int)(23*br));g.Restore(sv);}
  void Traffic(){
    var sv=g.Save();g.SetClip(new Rectangle(393,281,226,93),CombineMode.Intersect);
    BGR(392,333,230,5,0x725771);BGL(392,333,620,333,1,0xeead93);
    for(int j=0;j<3;j++)BGP(0x886679,230,418+j*91,337,423+j*91,337,424+j*91,375,417+j*91,375);
    for(int i=0;i<5;i++){
      float p=(time*(i%2==0?51:62)+(i%2==0?i*48:i*72)-camX*.05f+9130)%290;
      int dir=i%2==0?1:-1;
      float h=i%2==0?330:333;
      var st=g.Save();g.TranslateTransform(dir>0?360+p:658-p,h);g.ScaleTransform(dir*.76f,.76f);
      BGP(0xffd389,64,8,-5,39,-9,39,-2,8,-1);
      BGP(i%2==0?0x604e68:0x87647a,243,-14,-2,-13,-8,-8,-9,-6,-13,3,-13,8,-8,14,-6,14,-2);
      BGP(0xffd1a0,169,-6,-8,-4,-12,2,-12,6,-8);
      BGE(-8,-2,2.5f,2.5f,0x60475c);BGE(8,-2,2.5f,2.5f,0x60475c);
      BGE(13,-4,2,1.5f,0xffffbd);BGE(13,-4,7,5,0xffdc94,46);BGE(-13,-5,2,1.6f,0xff8068);g.Restore(st);}
    BGL(392,330,619,330,1,0x665875,178);g.Restore(sv);}
  void Flock(){
    float drift=(time*37+camX*.037f)%1290;
    for(int j=0;j<9;j++){
      int rank=(j+1)/2;
      float p=1010-drift+rank*26+(j%2==0?7:-4);
      if(p< -10||p>1010)continue;
      float h=105+(j%2==0?1:-1)*rank*8+13*Sin(time*.84f+j*.43f)+11*Sin(time*.41f);
      float k=Sin(time*(5.4f+.16f*j)+j*5.6f),w=8.3f-2*k*k;
      int c=scene==4?0x503e59:0x331e3d;
      BGU(c,186,1.2f,p-w,h-k*5,p-5,h-3-k*2,p-2,h-1,p,h+1,p+1,h-2,p+6,h-2-k*2,p+w,h-k*5);}}
  void LivingHands(float x,float y,float size,float turn,int color){
    var sv=g.Save();g.TranslateTransform(x,y);g.RotateTransform(turn);g.ScaleTransform(size,size);
    float a=Sin(x)*3+time*.29f,b=a/12+1.4f;
    BGL(-3,42,-3+21*Sin(b),42-21*Sin(b+1.571f),3,color);
    BGL(-3,42,-3+29*Sin(a),42-29*Sin(a+1.571f),1.97f,color);
    BGE(-3,42,3.5f,3.5f,color);BGE(-3,42,1.2f,1.2f,0xffedd2);
    g.Restore(sv);}
  void LivingScene(){
    if(scene==0||scene==12)return;
    var outer=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
    if(scene<=3||scene==11){LivingHome();g.Restore(outer);return;}
    int key=scene==4?4:scene==5?5:6;
    float shake=LivingChase;
    var city=g.Save();
    if((scene==4||scene==5)&&pursuitAge>0){
      g.TranslateTransform(-2+1.32f*shake*Sin(time*34),-1+1.17f*shake*Sin(time*26));g.ScaleTransform(1.004f,1.005f);}
    if(key==4){
      Traffic();
      for(int k=0;k<3;k++){
        WindowLight(-43,149,1.17f,1,k==1?1:2,k,2.3f*k);
        WindowLight(1032,129,1.23f,-1,k==1?2:1,k,1.9f*k-2);
        WindowLight(126,202,.98f,1,2,k,3*k+1);
        WindowLight(903,271,1.13f,-1,2,k,2*k+3);}}
    else if(key==5){
      LivingHands(180,164,1.38f,-6,0x43394e);LivingHands(867,238,1.18f,7,0x57415a);
      LivingHands(470,307,.69f,8,0x996a7c);LivingHands(348,227,.5f,-6,0x795d70);}
    else{
      LivingHands(102,236,.91f,0,0x48284c);LivingHands(605,293,.48f,0,0x97576c);
      WindowLight(-42,294,1.09f,1,1,0,2);WindowLight(1061,233,1.28f,-1,2,0,4);}
    g.Restore(city);Flock();NewScroll(key,camX);
    if(shake>0)BGP(0x3b2348,(int)(60*shake),0,0,145,0,185,100,118,275,250,560,0,560);
    g.Restore(outer);}
}

