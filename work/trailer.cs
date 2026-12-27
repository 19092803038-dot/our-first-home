#if TEST
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using System.Linq;
partial class Love {
 // Optional recording of actual client frames at 60 Hz. Never linked into the shipped EXE.
 void MakeTrailer(){
  skipCuts=true;
  Directory.CreateDirectory("trailer");
  var song=new HomeSong();
  int frame=0;
  using(var snd=new BinaryWriter(File.Create("trailer/film.pcm")))
  using(var bmp=new Bitmap(1280,720))
  using(var gr=Graphics.FromImage(bmp)){
   var buf=new short[800];var data=new byte[1600];
   Action<int,Action<int>> film=(count,input)=>{
    for(int j=0;j<count;j++){
     if(input!=null)input(j);
     for(int i=0;i<3;i++)UpdateGame(1f/180);
     var transform=gr.Save();gr.Clear(ink);gr.TranslateTransform(0,1.6f);gr.ScaleTransform(1.28f,1.28f);PaintGame(gr);
     float opacity=1-Math.Min(1,Math.Min(j,count-1-j)/9f);
     if(opacity>0)Rect(0,-2,1000,565,BGC(0x281e32,(int)(255*opacity)));gr.Restore(transform);
     bmp.Save("trailer/"+(frame++).ToString("D4")+".jpg",System.Drawing.Imaging.ImageFormat.Jpeg);
     song.Render(buf,ScoreScene);
     for(int k=0;k<buf.Length;k++)buf[k]=(short)(Math.Min(32760,Math.Max(-32760,buf[k]*2)));
     Buffer.BlockCopy(buf,0,data,0,data.Length);snd.Write(data);
    }
    Console.WriteLine("Rendered "+frame);
   };
   Enter(1);ReadAll();task=1;x=525;
   film(116,j=>{if(j==12)keys.Add(Keys.D);if(j==56)keys.Clear();if(j==70)Use();});
   Enter(4);ReadAll();x=924;camX=650;camY=-16;speed=WalkSpeed;on=floors[1];y=420;keys.Add(Keys.D);
   film(151,j=>{if(j==27||j==121)Press(Keys.Space);});
   Enter(0);albumMask=31;SelectMenu(3);
   film(147,j=>{if(j==72)Press(Keys.D5);});CloseAlbum();
   Enter(1);Enter(9);ReadAll();keys.Add(Keys.D);runMask=7;memories=3;
   film(207,j=>{if(j==10||j==81||j==163)Press(Keys.Space);if(j==129)Press(Keys.G);});
   Enter(8);ReadAll();Use();x=380;keys.Add(Keys.E);
   film(125,null);
   Enter(8);ReadAll();Use();wave=1;hearts=1;love=5;x=272;Shot("cracked");Press(Keys.J);
   film(126,null);
   hearts=3;x=115;wave=1;clock=0;love=5;runMask=31;memories=5;prizes.Clear();inv=0;
   film(211,j=>{if(j==26)Press(Keys.J);if(j==50)Shot("charge");if(j==107)Shot("flight2");if(j==187)Shot("shared");});
  }
 }
}
#endif
