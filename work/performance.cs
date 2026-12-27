#if TEST
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
partial class Love {
 void MeasureCut(int w){
   skipCuts=true;Enter(1);runMask=31;memories=5;Enter(8);ReadAll();Use();hearts=3;wave=1;love=Need;x=116;dir=1;
   using(var bmp=new Bitmap(w,w*56/100,System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
   using(var gr=Graphics.FromImage(bmp)){
    gr.ScaleTransform(w/1000f,w/1000f);
    for(int k=0;k<4;k++)PaintGame(gr);
    var watch=new Stopwatch();var span=new List<double>();
    int swaps=0;var prev=BGstill;
    Press(Keys.J);Require(LastActive,"finishing move");
    for(int i=0;i<241&&LastActive&&movie==null;i++){
      for(int j=0;j<3;j++)UpdateGame(1f/180);
      if(movie!=null)break;
      watch.Restart();PaintGame(gr);gr.Flush();watch.Stop();
      if(prev!=BGstill)swaps++;prev=BGstill;
      span.Add(watch.Elapsed.TotalMilliseconds);
    }
    Require(movie!=null,"Victory transition");
    span.Sort();
    Console.WriteLine("Finale @"+w+" samples "+span.Count+", BG rebuilds "+swaps+" avg "+span.Average().ToString("F2")+"ms P95 "+span[(int)(span.Count*.95)].ToString("F2")+"ms peak "+span.Max().ToString("F2")+"ms, >16.67ms "+span.Count(v1=>v1>16.667));
    Require(swaps==0,"No backdrop reload on zoom");Enter(0);
   }
 }
}
#endif
