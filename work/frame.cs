using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
partial class Love{
 int screenPixels;
 Bitmap actionFrame;
 Graphics actionCanvas;
 void ReleaseFrame(){
  if(actionCanvas!=null)actionCanvas.Dispose();actionCanvas=null;
  if(actionFrame!=null)actionFrame.Dispose();actionFrame=null;
 }
 void PaintGame(Graphics gr){
   float[] m;using(var mx=gr.Transform)m=mx.Elements;
   screenPixels=(int)Math.Round(m[0]*1000);
   const int cap=1100;
   if(LastActive&&screenPixels>cap&&movie==null){
    if(actionFrame==null){
      actionFrame=new Bitmap(cap,cap*56/100,PixelFormat.Format32bppPArgb);
      actionCanvas=Graphics.FromImage(actionFrame);actionCanvas.ScaleTransform(cap/1000f,cap/1000f);
    }
    PaintContent(actionCanvas);
    var st=gr.Save();
    gr.InterpolationMode=InterpolationMode.NearestNeighbor;gr.PixelOffsetMode=PixelOffsetMode.Half;
    gr.CompositingMode=CompositingMode.SourceCopy;
    gr.DrawImage(actionFrame,new Rectangle(0,0,1000,560),0,0,actionFrame.Width,actionFrame.Height,GraphicsUnit.Pixel);
    gr.Restore(st);g=gr;
   }else PaintContent(gr);
 }
}
