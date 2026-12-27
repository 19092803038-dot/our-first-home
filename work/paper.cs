using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
partial class Love {
  // All layers are drawn in world coordinates. Cache still paintings at the actual screen scale.
  static Color BGC(int rgb,int opacity=255){return Color.FromArgb(opacity,rgb>>16,(rgb>>8)&255,rgb&255);}
  void BGR(float x,float y,float w,float h,int c,int a=255){Rect(x,y,w,h,BGC(c,a));}
  void BGE(float x,float y,float w,float h,int c,int a=255){using(var b=new SolidBrush(BGC(c,a)))g.FillEllipse(b,x-w,y-h,2*w,2*h);}
  void BGL(float x,float y,float X,float Y,float w,int c,int a=255){using(var p=new Pen(BGC(c,a),w)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x,y,X,Y);}}
  void BGB(float y,float h,int c,int d,float x=0,float w=1000){using(var b=new LinearGradientBrush(new RectangleF(x-1,y-1,w+2,h+2),BGC(c),BGC(d),90))g.FillRectangle(b,x,y,w,h);}
  PointF[] BGPts(float[] z){PointF[] p=new PointF[z.Length/2];for(int i=0;i<p.Length;i++)p[i]=new PointF(z[i*2],z[i*2+1]);return p;}
  void BGP(int c,int a,params float[] pts){using(var b=new SolidBrush(BGC(c,a)))g.FillPolygon(b,BGPts(pts));}
  void BGQ(int c,int a,params float[] pts){using(var b=new SolidBrush(BGC(c,a)))using(var p=new GraphicsPath()){p.AddBeziers(BGPts(pts));p.CloseFigure();g.FillPath(b,p);}}
  void BGU(int c,int a,float width,params float[] pts){using(var p=new Pen(BGC(c,a),width))g.DrawBeziers(p,BGPts(pts));}
  void BGO(float x,float y,float r,int c,int a,float w){using(var p=new Pen(BGC(c,a),w))g.DrawEllipse(p,x-r,y-r,r*2,r*2);}
  void BGHalo(float x,float y,float r,int c,int a){for(int i=1;i<=16;i++)BGE(x,y,r*i/16,r*i/16,c,a);}
  float BGSin(float a){return (float)Math.Sin(a);}
  void PaperWash(Bitmap sheet){
   var r=new Rectangle(0,0,sheet.Width,sheet.Height);
   var data=sheet.LockBits(r,ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
   try{int count=data.Stride*data.Height;var pixels=new byte[count];
    System.Runtime.InteropServices.Marshal.Copy(data.Scan0,pixels,0,count);
    int seed=71;
    for(int i=0;i<count;i+=4){
     seed=unchecked(seed*1664525+1013904223);
     int grain=(seed>>29);
     for(int j=0;j<3;j++)pixels[i+j]=(byte)Math.Min(255,Math.Max(0,pixels[i+j]+grain));
    }
    System.Runtime.InteropServices.Marshal.Copy(pixels,0,data.Scan0,count);
   }finally{sheet.UnlockBits(data);}}
  Bitmap BGstill;
  int BGlast=-1;
  void Place(int s,float scroll){
    var st=g.Save();
    int key=((s==11||s==12)&&!CompleteBook?1:s==12?0:s==2||s==3?1:s>=6&&s<=10?6:s);
    int w=Math.Max(1000,Math.Min(3000,screenPixels));
    if(BGstill==null||w!=BGstill.Width||key!=BGlast){
      if(BGstill!=null)BGstill.Dispose();
      BGstill=new Bitmap(w,(int)Math.Ceiling(w*.56),PixelFormat.Format32bppPArgb);
      Graphics targetGraphics=g;
      using(var canvas=Graphics.FromImage(BGstill)){
        g=canvas;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(w/1000f,BGstill.Height/560f);
        if(key==0)NewCover();else if(key==1||key==11)NewHome(key==11);else NewCity(key);
      }
      PaperWash(BGstill);g=targetGraphics;BGlast=key;}
    g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
    // Camera shiver is restricted to the distant skyline. The walkable surface is steady.
    if((s==4||s==5)&&pursuitAge>0){
      var sh=g.Save();float tremor=LivingChase;
      g.TranslateTransform(-2+1.32f*tremor*BGSin(time*34),-1+1.17f*tremor*BGSin(time*26));
      g.ScaleTransform(1.004f,1.005f);g.DrawImage(BGstill,new Rectangle(0,0,1000,560),0,0,BGstill.Width,BGstill.Height,GraphicsUnit.Pixel);
      g.Restore(sh);
    }else g.DrawImage(BGstill,new Rectangle(0,0,1000,560),0,0,BGstill.Width,BGstill.Height,GraphicsUnit.Pixel);
    g.PixelOffsetMode=PixelOffsetMode.Default;g.SmoothingMode=SmoothingMode.AntiAlias;
    if(s==3)BGR(0,0,1000,560,0x2a213e,175);
    if(key==0){
      for(int i=0;i<6;i++){
        float xx=1020-((time*12+i*29+scroll*.05f)%1040);
        float yy=104+14*BGSin(i*3)+BGSin(time+i)*6;
        float q=BGSin(time*6+i)*3;
        BGU(0x453045,209,1.6f,xx-7,yy+q,xx-3,yy-3,xx-2,yy,xx,yy+2,xx+3,yy-2,xx+5,yy-2,xx+8,yy+q);}
    }
    for(int i=0;i<28;i++){float xx=(i*179+time*10)%1020-10,yy=(i*77+time*7)%491;
      BGE(xx+6*BGSin(i+time),yy,1.3f,1.3f,0xffedb2,84+(int)(66*BGSin(i+time*2)));}
    g.Restore(st);}
}
