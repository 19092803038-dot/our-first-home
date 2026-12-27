#if TEST
using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
partial class Love {
 void Simulate(float sec){for(int j=0;j<(int)Math.Ceiling(sec/.006f);j++)UpdateGame(.006f);}
 void TestPhotos(){
  Require(albumMask==31&&CompleteBook,"Full run unlocks five");
  Press(Keys.H);Require(scene==0&&runMask==0&&albumMask==31,"Menu only clears run");
  SelectMenu(3);Require(gallery&&!albumZoom,"Gallery");
  for(int i=0;i<5;i++){
   Press((Keys)((int)Keys.D1+i));Shot("album"+i);var pic=FullPhoto();
   Require(albumPage==i&&pic.Width>=1200,"Gallery page "+i);}
  Press(Keys.Enter);Require(albumZoom,"Open photo");Shot("photo");
  Press(Keys.Right);Require(albumPage==0&&albumZoom,"Wrap");Press(Keys.Escape);Require(gallery&&!albumZoom,"Shrink");
  AlbumClick(AlbumHit(new PointF(350,250)));Require(albumZoom,"Click photo");
  Press(Keys.Escape);Press(Keys.Escape);Require(!gallery&&scene==0,"Leave album");
  Console.WriteLine("All five pictures load, resize, page and close");
 }
 void TestNewGame(){
  Enter(0);albumMask=0;savedPoint=null;best=0;Shot("cover",1920);Shot("front",1280);
  Require(coverArt.Width==1672&&coverArt.Height==941&&coverPixels.Width==1280&&coverPixels.Height==717,"Original PNG and 1:1 pixel cache");
  var held=coverPixels;Shot("cache",1280);Require(held==coverPixels,"Menu resize cached");
  Enter(0);albumMask=0;SelectMenu(3);Shot("locked");Press(Keys.Enter);
  Require(gallery&&!albumZoom&&!HasPhoto(0),"Cannot reveal locked page");Press(Keys.Escape);
  Enter(1);Enter(4);ReadAll();
  var first=prizes.First(q=>q.kind==10);x=first.x;y=420;camX=x-320;UpdateGame(.006f);Simulate(.34f);
  Require(runMask==1&&albumMask==1&&score>=500,"First memento");Shot("found");
  hp=2;x=1811;on=floors.First(f=>f.Covers(x)&&f.baseY==366);y=on.y;flock[1].gone=true;UpdateGame(.006f);
  Require(saveIndex==1&&safeX==1810&&savedPoint.health==2,"Lamp");
  int wasScore=score;string snapshot=savedPoint.Encode();savedPoint=null;retrace=null;albumMask=0;
  Enter(0);RestoreFiles();
  Require(!storageError&&HasSave&&savedPoint.Encode()==snapshot&&albumMask==1,"On-disk round trip");
  Require(Bookmark.Parse("7;4;1")==null&&Bookmark.Parse("6;4")==null,"Truncated bookmark");
  SelectMenu(2);
  Require(x==1810&&y==366&&hp==2&&runMask==1&&score==wasScore&&flock[1].gone&&prizes.First(p=>p.kind==10).taken,"Resume state");
  Require(talk.Count==0,"Skip repeated intro");inv=0;Hit();inv=0;Hit();Simulate(.75f);Require(Defeated,"Life loss");
  Press(Keys.R);Require(!Defeated&&hp==4&&x==1810&&runMask==1,"Lamp respawn");
  x=3020;on=floors.First(f=>f.Covers(x)&&f.baseY==444);y=on.y;UpdateGame(.006f);
  Require(retrace!=null&&retrace.missing==1&&retrace.lamp==1,"Recollection mark");
  Press(Keys.Escape);Shot("pause");Press(Keys.Escape);
  Enter(8);ReadAll();Use();hearts=3;love=5;wave=1;Press(Keys.J);
  Require(shot>1&&LastActive,"Last skill");Simulate(3.5f);
  Require(scene==10&&!CompleteBook&&movie==null&&ScoreScene==13&&talk.Count>0,"Missing bypasses CG");
  ReadAll();Simulate(3.56f);Require(scene==11&&Current.Contains("星期日"),"Alternate path");
  ReadAll();x=558;Use();Simulate(.86f);reading=999;Shot("note");
  Require(task==1&&talk.Count>0&&!editing,"Reading his note");ReadAll();Simulate(1.8f);Shot("bad");
  Require(scene==12&&retrace!=null&&albumMask==1,"Melancholy ending complete");
  Press(Keys.B);Require(scene==4&&saveIndex==1&&x==1810&&runMask==1&&retrace==null,"Revisit first missed item");
  albumMask=31;
  for(int k=0;k<31;k++){
   runMask=k;Enter(8);ReadAll();Use();hearts=Shield;goodbye=.909f;UpdateGame(.006f);
   Require(scene==10&&movie==null&&talk.Count>0&&ScoreScene==13,"Incomplete mask "+k);
  }
  Console.WriteLine("Album locks, file restore, death at lamp, recovery and all 31 incomplete masks OK");
  Enter(1);Enter(9);ReadAll();hp=3;Press(Keys.G);Hit();
  Require(hp==3&&guardTime==0&&guardCooldown>0,"Guard");inv=0;Hit();Require(hp==2,"Single guard");Simulate(.9f);
  Press(Keys.Tab);Require(sheLeads,"Switch leader");keys.Add(Keys.E);Require(TeamJump()<-648,"Link jump");keys.Clear();
  on=null;y=304;v=70;keys.Add(Keys.Space);TeamTick(.05f);Require(glide>0&&TeamGravity()<1480,"Glide");
  keys.Clear();y=420;v=0;on=floors[0];x=812;camX=520;inv=0;leadMix=1;
  Simulate(.57f);Shot("alarm");Simulate(.46f);Require(panicTime>0&&TeamJump()==-648,"Worry wave");
  Press(Keys.F);Simulate(.28f);Require(panicTime==0&&hugTime>0&&hp==2,"No healing hug");Shot("hug");
  Simulate(.55f);x=1002;TeamTick(.01f);x=1080;y=563;on=null;v=820;TeamTick(.01f);Require(rescueGrace>0,"Ledge warning");
  Press(Keys.E);Simulate(.57f);Require(rescueFlight==0&&on!=null&&hp==2,"Partner rescue");
  x=Gate();on=floors.First(f=>f.Covers(x));y=on.y;v=0;Use();Simulate(1.26f);Require(help==1,"Cross first gap");
  Enter(0);SelectMenu(2);Require(scene==9&&help==1&&x==1938&&limitX==1905&&hp==2,"Resume crossed bridge");
  Enter(0);Enter(8);ReadAll();Use();Press(Keys.G);Require(guardTime==0,"Gale cannot be guarded");
  Enter(1);Enter(0);albumMask=0;
  Console.WriteLine("Guard, swap, jump, glide, fear, hug, ledge rescue and bridge resume OK");
 }
}
#endif
