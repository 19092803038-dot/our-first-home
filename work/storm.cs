using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
partial class Love {
 const float GripGrace=.38f;
 float hurt,freeze,windGap;
 bool Defeated{get{return hp==0&&(Fight||Run);}}
 bool Gale{get{return scene==8&&task==2&&Skill==4&&shot<=0&&recoil<=0&&hearts<Shield&&clock<3.65f;}}
 bool WindLoose{get{return Gale&&!steady&&clock>.16f;}}
 bool gustSound;
 bool GripKey{get{return keys.Contains(Keys.E)||keys.Contains(Keys.Enter);}}
 void WindTick(float dt){
  if(clock<.02f&&clock>0&&!gustSound){Sound(5);gustSound=true;}
  steady=Gale&&GripKey;
  if(clock<1.03f||!Gale){wind=0;return;}
  if(steady){wind=0;return;}
  x=Math.Max(91,x-259*dt);
  wind=Math.Min(GripGrace,wind+dt);
  if(wind>=GripGrace&&inv<=0){
   Hit();wind=0;
   until=0;
  }
 }
 void GustArt(){
  float amount=Smooth(clock/.98f)*(1-Smooth((clock-3.55f)/.64f));
  float px=825+6*Sin(time*2.4f),py=181+6*Sin(time*2.7f);
  // A pencil spiral at the monster's mouth opens into sweeping ribbons.
  var st=g.Save();g.TranslateTransform(px,py);
  g.ScaleTransform(.34f+amount*.66f,.34f+amount*.66f);
  for(int j=0;j<3;j++){
   g.RotateTransform(120+Sin(time*8)*6);
   Nib("-28 -2 c -26 -19 -11 -23 1 -22 c 15 -20 20 -5 11 2",0xffefd4,2.3f,197);
  }
  g.Restore(st);
  for(int j=0;j<42;j++){
   float u=(time*(.68f+.077f*(j%6))+j*.41771f)%1;
   float p=px-942*u,h=py+(91+(j*57)%328-py)*Smooth(u*2)+Sin(time*6+j)*17;
   float a=amount*Smooth(u*9)*(1-Smooth((u-.73f)/.27f));
   if(a<.01f)continue;
   float len=45+(j*13)%78,bend=17*Sin(time*3+j*3);
   using(var pen=new Pen(BGC(j%3==1?0xbfe4fc:0xfff7d4,(int)(a*177)),j%4==1?2.35f:1.23f)){
    pen.StartCap=pen.EndCap=LineCap.Round;
    g.DrawBezier(pen,p,h,p-18,h+bend,p-len*.51f,h+bend,p-len,h+3);
   }
   if(j%6==1){
    var leaf=g.Save();g.TranslateTransform(p,h);g.RotateTransform(u*620+j);
    Wash("-9 -5 l 9 -5 l 7 5 l -9 4 z",0xffebd5,0x925755,.7f,(int)(a*207));
    Nib("-5 -1 l 5 -1",0xc25957,1,(int)(a*201));g.Restore(leaf);
   }
  }
  if(!Gale||Defeated)return;
  if(steady){
   Glow(x,y-57,82,gold);
   using(var shield=new Pen(BGC(0xffe6a0),2.2f))g.DrawEllipse(shield,x-77,y-134,154,149);
   HeartSymbol(x,y-142,10,rose,cream);
  }
  Scrap(325,87,265,43,steady?BGC(0x375961,238):BGC(0x712e42,241),true);
  Txt(steady?"牵紧了   ·   保持按住 E":clock<1.03f?"狂风将至   ·   按住 E 牵手":"快按住 E！松手会受伤",458,94,17,cream,true);
  float fill=steady?1:clock<1.03f?1-Sat(clock/1.03f):Sat(wind/GripGrace);
  Rect(336,122,242*fill,3,steady?teal:gold);
 }
 void FailurePanel(){
  float f=Smooth((.46f-hurt)/.41f);if(f<=0)return;
  Rect(0,0,1000,560,BGC(0x23172f,(int)(144*f)));
  var st=g.Save();g.TranslateTransform(0,(1-f)*365);
  Scrap(235,154,530,251,BGC(0xffecd4,253),true);
  Tape(283,155,-9);Tape(726,399,-12,1);
  HeartSymbol(500,193,16,rose,redInk);
  Txt(Duo?"再握紧一点，好吗？":"这次，换我等你。",500,222,30,sepia,true,true);
  Txt(Run?"从最近的存档点继续，保留已收集的回忆和金币。":"从这场战斗重新开始，注意出招前的预警。",500,276,17,sepia,true);
  Scrap(362,322,276,45,rose,true);Txt("回车   /   R      再试一次",500,331,18,cream,true);
  Txt("H   返回封面",500,374,13,sepia,true);g.Restore(st);
 }
 void RetryAfterLoss(){
  if(!Defeated||hurt>0)return;
  hp=4;keys.Clear();paused=false;combo=0;
  if(Run){Respawn();SavePoint();Hint("从存档点出发，回忆和金币都还在。");}
  else Enter(scene);
 }
}
