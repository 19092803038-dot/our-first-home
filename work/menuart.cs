using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

partial class Love {
 // Decode the original PNG only once. Resample from it (never from a
 // previous resize) into the actual screen pixels, not a 1000px intermediate.
 Bitmap coverPixels;
 static void RestoreInk(Bitmap canvas){
    int w=canvas.Width,h=canvas.Height;
    var d=canvas.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
    try{
     int pitch=d.Stride;
     var pix=new byte[pitch*h];var light=new byte[w*h];
     Marshal.Copy(d.Scan0,pix,0,pix.Length);
     Parallel.For(0,h,row=>{
       int p=row*pitch,k=row*w;
       for(int j=0;j<w;j++,p+=4)light[k++]=(byte)((pix[p]+pix[p+1]*2+pix[p+2])>>2);
     });
     // Small, limited luma correction restores thin lines lost in the resize.
     // Leave the flat sky, the paper grain and hue alone.
     Parallel.For(1,h-1,row=>{
      int p=row*pitch+4,k=row*w+1;
      for(int j=1;j<w-1;j++,p+=4,k++){
       int edge=light[k]*4-light[k-w]-light[k+w]-light[k-1]-light[k+1];
       if(edge<10&&edge> -10)continue;
       int add=Math.Min(12,Math.Max(-12,edge/7));
       for(int t0=0;t0<3;t0++)pix[p+t0]=(byte)Math.Max(0,Math.Min(255,pix[p+t0]+add));
      }
     });
     Marshal.Copy(pix,0,d.Scan0,pix.Length);
    }finally{canvas.UnlockBits(d);}
 }
 void PaintCoverArt(){
    float[] m;
    using(var matrix=g.Transform)m=matrix.Elements;
    int w=Math.Max(1,(int)Math.Round(m[0]*1000)),h=Math.Max(1,(int)Math.Round(m[3]*560));
    int l=(int)Math.Round(m[4]),t0=(int)Math.Round(m[5]);
    if(coverPixels==null||coverPixels.Width!=w||coverPixels.Height!=h){
      if(coverPixels!=null)coverPixels.Dispose();
      coverPixels=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
      using(var gr=Graphics.FromImage(coverPixels))
      using(var attr=new ImageAttributes()){
       attr.SetWrapMode(WrapMode.TileFlipXY);
       gr.CompositingMode=CompositingMode.SourceCopy;
       gr.InterpolationMode=InterpolationMode.HighQualityBicubic;
       gr.PixelOffsetMode=PixelOffsetMode.Half;
       float crop=coverArt.Width*h/(float)w;
       gr.DrawImage(coverArt,new Rectangle(0,0,w,h),0,(coverArt.Height-crop)*.5f,coverArt.Width,crop,GraphicsUnit.Pixel,attr);
      }
      if(w>=400&&w!=coverArt.Width)RestoreInk(coverPixels);
    }
    var st=g.Save();g.ResetTransform();g.CompositingMode=CompositingMode.SourceCopy;
    g.DrawImageUnscaled(coverPixels,l,t0);g.Restore(st);
 }
}
