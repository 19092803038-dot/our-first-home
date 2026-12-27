using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

partial class Love{
 bool gallery,albumZoom;
 int albumPage,albumOver=-1,photoIndex=-1;
 Bitmap pagePicture;
 readonly Bitmap[] smallPictures=new Bitmap[5];
 readonly string[] albumNotes={
   "那天加班回来，钥匙还没转完，\n就闻到了葱花的香味。\n\n他说，刚出锅，趁热吃。\n我看见灶台上还搁着一碗，\n连筷子都没动过。",
   "屋里空得连说话都有回声。\n他把新钥匙放在我手心，\n小声说了句，欢迎回家。\n\n我也回了一句。\n屋子把两声「回家」还给了我。",
   "领证那天，公交车坐反了。\n我捏着那张车票，一站一站\n地数，没舍得叫醒他。\n\n那天回家的路，\n我想再走一次。",
   "明明是他约我看的电影，\n散场时，他连结局都没记住。\n\n他说，旁边的人笑起来，\n比银幕上好看。\n我把票根藏了好多年。",
   "婚礼上，他的手心全是汗。\n我在他手背上轻轻敲了两下，\n他也回了两下。\n\n后来，哪怕隔着厚厚的手套，\n我也认得这个暗号。"
 };
 readonly string[] albumPlaces={"账单街道","账单街道","债务高塔","账单风暴","账单风暴"};
 readonly string[] albumClues={
   "越过第一张红色账单，\n留意街边的亮光。",
   "经过第一盏路灯，\n跳上高处的纸台。",
   "巨型印章的上方，\n有一处窄窄的落脚点。",
   "钟摆来回扫过时，\n抬头看看上方的纸台。",
   "牵手跨过第二座断桥，\n从碎裂的纸台跳向高处。"
 };
 int AlbumCount{get{int count=0;for(int j=0;j<5;j++)if(HasPhoto(j))count++;return count;}}
 bool HasPhoto(int j){return (albumMask&(1<<j))!=0;}
 void ExtraChoice(int which,RectangleF box){
   var st=g.Save();g.TranslateTransform(box.X,box.Y);
   float w=box.Width,h=box.Height;
   bool resume=which==2,dim=resume&&!HasSave;
   Color text=dim?BGC(0xe1ccd1):BGC(0xffe6de),edge=dim?BGC(0xb29eb1):BGC(0xe7b4a9);
   using(var p=new GraphicsPath()){
     p.AddPolygon(new[]{new PointF(9,1),new PointF(w-9,1),new PointF(w-9,5),new PointF(w-5,5),new PointF(w-5,9),new PointF(w-1,9),new PointF(w-1,h-9),new PointF(w-5,h-9),new PointF(w-5,h-5),new PointF(w-9,h-5),new PointF(w-9,h-1),new PointF(9,h-1),new PointF(9,h-5),new PointF(5,h-5),new PointF(5,h-9),new PointF(1,h-9),new PointF(1,9),new PointF(5,9),new PointF(5,5),new PointF(9,5)});
     using(var b=new LinearGradientBrush(new RectangleF(0,0,w,h),BGC(dim?0x594956:0x795470,226),BGC(0x463952,230),88))g.FillPath(b,p);
     using(var pen=new Pen(edge,1.4f))g.DrawPath(pen,p);}
   for(int j=0;j<4;j++){float u=j%2==0?12:w-12,v=j<2?9:h-9;Star(u,v,2.25f,edge);}
   if(resume){
     using(var pen=new Pen(text,2.1f)){g.DrawArc(pen,31,16,19,19,-132,282);}
     Poly(text,29,22,30,14,37,20);
     Stroke(40,20,40,26,1.6f,text);Stroke(40,26,45,28,1.6f,text);
     Txt("继续游戏",112,4,17,text,true);
     Txt(dim?"暂无存档":SaveLabel,112,27,12,dim?edge:BGC(0xffcfaa),true);
   }else{
     var icon=g.Save();g.TranslateTransform(44,25);g.RotateTransform(-9);
     using(var pen=new Pen(text,1.7f))g.DrawRectangle(pen,-11,-9,21,18);
     BGE(4,-4,2,2,0xffecde);Stroke(-10,4,-4,-2,1.4f,text);Stroke(-4,-2,3,4,1.4f,text);Stroke(2,3,6,0,1.4f,text);Stroke(6,0,10,4,1.4f,text);g.Restore(icon);
     Txt("回忆相册",114,12,18,text,true);}
   g.Restore(st);}
 void OpenAlbum(){
   gallery=true;albumZoom=false;albumOver=hover=-1;
   menuChoice=3;keyboardMenu=true;keys.Clear();Cursor=Cursors.Default;
   albumPage=0;if(AlbumCount>0)while(albumPage<4&&!HasPhoto(albumPage))albumPage++;
   Sound(3);}
 void DropPage(){
   if(pagePicture!=null){pagePicture.Dispose();pagePicture=null;}photoIndex=-1;}
 void CloseAlbum(){
   albumZoom=gallery=false;albumOver=hover=-1;keys.Clear();menuChoice=3;keyboardMenu=true;
   Cursor=Cursors.Default;DropPage();}
 Bitmap FullPhoto(){
   if(photoIndex==albumPage&&pagePicture!=null)return pagePicture;
   DropPage();
   using(var src=Res("photo"+albumPage))using(var im=new Bitmap(src))pagePicture=new Bitmap(im);
   photoIndex=albumPage;return pagePicture;}
 Bitmap SmallPhoto(int n){
   if(smallPictures[n]==null){
     using(var src=Res("photo"+n))using(var im=new Bitmap(src)){
       var mini=new Bitmap(164,92);
       using(var painter=Graphics.FromImage(mini)){
         painter.InterpolationMode=InterpolationMode.HighQualityBilinear;
         painter.DrawImage(im,0,0,164,92);}
       smallPictures[n]=mini;}}
   return smallPictures[n];}
 void ShowPhoto(int j){
   albumPage=(j+5)%5;
   if(!HasPhoto(albumPage))albumZoom=false;
   Sound(0);}
 void AlbumStep(int delta){
   int j=albumPage;
   for(int n=0;n<5;n++){j=(j+5+delta)%5;if(!albumZoom||HasPhoto(j))break;}
   if(j!=albumPage)ShowPhoto(j);}
 int AlbumHit(PointF p){
   if(albumZoom)return AlbumCount<2?8:p.X<85?6:p.X>915?7:8;
   if(new RectangleF(793,48,142,42).Contains(p))return 5;
   if(new RectangleF(66,445,57,54).Contains(p))return 6;
   if(new RectangleF(877,445,57,54).Contains(p))return 7;
   if(new RectangleF(92,121,518,292).Contains(p)&&HasPhoto(albumPage))return 8;
   for(int i=0;i<5;i++)if(new RectangleF(173+i*135,438,114,67).Contains(p))return i;
   return -1;}
 void AlbumClick(int action){
   if(action<0)return;
   if(action==5)CloseAlbum();
   else if(action==6||action==7)AlbumStep(action==6?-1:1);
   else if(action==8&&HasPhoto(albumPage)){albumZoom=!albumZoom;albumOver=-1;}
   else if(action<5)ShowPhoto(action);}
 void AlbumKey(Keys k){
   albumOver=-1;
   if(k==Keys.Escape||k==Keys.Back){if(albumZoom)albumZoom=false;else CloseAlbum();return;}
   if(k==Keys.Left||k==Keys.A||k==Keys.Up||k==Keys.W)AlbumStep(-1);
   else if(k==Keys.Right||k==Keys.D||k==Keys.Down||k==Keys.S||k==Keys.Tab)AlbumStep(1);
   else if(k==Keys.Space||k==Keys.Enter||k==Keys.E){if(HasPhoto(albumPage))albumZoom=!albumZoom;}
   else if(k>=Keys.D1&&k<=Keys.D5)ShowPhoto((int)k-(int)Keys.D1);}
 void AlbumArrow(int side,float p,float h){
   var col=albumOver==(side<0?6:7)?redInk:sepia;
   Dot(p,h,20,20,col);Dot(p,h,17,17,albumOver==(side<0?6:7)?rose:BGC(0x925867));
   Stroke(p-3*side,h-7,p+4*side,h,2.2f,cream);Stroke(p+4*side,h,p-3*side,h+7,2.2f,cream);}
 void AlbumLock(float x,float y,float r){
   using(var p=new Pen(sepia,1.8f*r))g.DrawArc(p,x-4*r,y-7*r,8*r,11*r,172,200);
   Card(x-7*r,y-2*r,14*r,10*r,sepia,3);Dot(x,y+2*r,1.3f*r,1.3f*r,cream);}
 void PaintAlbum(){
   if(albumZoom&&HasPhoto(albumPage)){
     Rect(0,0,1000,560,BGC(0x241a2a));
     g.DrawImage(FullPhoto(),new RectangleF(2,0,996,560));
     Scrap(384,507,232,36,BGC(0x432939,197));Txt("点击照片或按 Esc 收起",500,514,15,cream,true);
     if(AlbumCount>1){AlbumArrow(-1,45,273);AlbumArrow(1,955,273);}
     return;}
   Rect(0,0,1000,560,BGC(0x352134,180));
   Scrap(43,32,914,486,BGC(0x864958),true);
   Scrap(54,41,892,467,BGC(0xf6dfbc));Scrap(56,39,888,465,BGC(0xffeed2));
   int n=albumPage;bool open=HasPhoto(n);
   Crest(95,70,21);Txt("回忆相册",129,53,28,sepia,false,true);
   Txt("收集进度   "+AlbumCount+" / 5",289,61,14,redInk);
   Scrap(799,52,128,33,albumOver==5?rose:sepia,true);Txt("Esc    返回主页",862,58,14,cream,true);
   Stroke(80,99,918,99,1,BGC(0xcd9a85));
   for(int i=0;i<8;i++){float h=119+i*41;
     Dot(628,h,4,4,sepia);Dot(646,h,4,4,sepia);Stroke(629,h-1,646,h-1,3,BGC(0xbc855d));Stroke(629,h-2,646,h-2,1,cream);}
   Scrap(81,112,538,310,albumOver==8?BGC(0xffd294):BGC(0xfffdf6));
   if(open){
     g.DrawImage(FullPhoto(),new RectangleF(92,121,518,292));
     Scrap(492,375,106,29,BGC(0x422e3e,191));Txt("回车   放大",545,380,13,cream,true);
   }else{
     Rect(92,121,518,292,BGC(0xf1d6bc));
     for(int j=0;j<13;j++)for(int i=0;i<7;i++)Dot(110+j*40,143+i*41,1.05f,1.05f,BGC(0xb4856d,86));
     Dot(351,228,63,63,BGC(0xffe8c9));BGO(351,228,65,0xc69b7a,168,1.25f);
     Token(n,351,227,1.82f);
     AlbumLock(351,315,1.4f);Txt("找到「"+keepsakes[n]+"」解锁照片",351,342,18,sepia,true);
   }
   Tape(107,119,-19);Tape(593,116,19,1);
   for(int i=0;i<7;i++)Stroke(671,203+i*29,913,203+i*29,.7f,BGC(0xcf997e,132));
   Txt("0"+(n+1)+"   /   05",676,121,15,redInk);
   Txt(open?photoTitles[n]:"未收录的回忆",675,151,23,sepia,false,true);
   if(open){
     var lines=albumNotes[n].Split('\n');
     for(int i=0;i<lines.Length;i++)Txt(lines[i],673,207+29*i,15,ink);
     Token(n,695,393,.76f);Txt(keepsakes[n],720,382,15,redInk);}
   else{
     Txt("去哪里找",674,208,16,redInk);Txt(albumPlaces[n],674,236,19,sepia,false,true);
     var lines=albumClues[n].Split('\n');for(int i=0;i<lines.Length;i++)Txt(lines[i],674,294+i*29,16,ink);
     HeartSymbol(685,389,8,rose,cream);Txt("拾取后就会收进这本相册",704,379,14,redInk);}
   Stroke(77,431,922,431,1,BGC(0xcd9a85));
   for(int i=0;i<5;i++){
      float p=176+i*135,h=442;
      if(i==n||albumOver==i)Card(p-3,h-3,114,62,i==n?rose:BGC(0xd6a78d),9);
      Card(p,h,108,56,cream,7);
      if(HasPhoto(i))g.DrawImage(SmallPhoto(i),new RectangleF(p+4,h+3,100,50));
      else{Rect(p+4,h+3,100,50,BGC(0xe9d0bc));Token(i,p+54,h+28,.78f);AlbumLock(p+88,h+41,.78f);}
      Dot(p+8,h+7,10,10,i==n?redInk:sepia);Txt((i+1).ToString(),p+8,h,11,cream,true);
   }
   AlbumArrow(-1,97,471);AlbumArrow(1,903,471);
   Txt("←  →   翻页        回车   放大照片        Esc   返回",500,527,14,cream,true);
 }
}
