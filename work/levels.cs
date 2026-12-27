using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Love {
class Ledge {
 public float left,baseY,w,x,y,timer;
 public string type;
 public bool Gone {get{return type=="fragile"&&timer>=.69f;}}
 public Ledge(float a,float b,float c,string f){x=left=a;w=b;y=baseY=c;type=f;}
 public bool Covers(float p){return p>=x-6&&p<=x+w+6&&!Gone;}
}
class Prize{
 public float x,y; public int kind; public bool taken;
 public Prize(float p,float h,int a){x=p;y=h;kind=a;}
}
class Hazard{
 public float x,y,delay; public string type;
 public Hazard(float p,float h,string a,float k){x=p;y=h;type=a;delay=k;}
}
class Flash{
 public float x,y,ttl,dx,dy; public Color color;public string label;
 public Flash(float a,float b,float sec,float u,float v,Color tint,string s){x=a;y=b;ttl=sec;dx=u;dy=v;color=tint;label=s;}
}
List<Ledge> floors=new List<Ledge>();
List<Prize> prizes=new List<Prize>();
List<Hazard> dangers=new List<Hazard>();
List<Flash> fx=new List<Flash>();
List<float> signs=new List<float>();
List<float> pads=new List<float>();
List<float> jumps=new List<float>();
List<float> saves=new List<float>();
List<float> bridges=new List<float>();
List<float> stops=new List<float>();
List<string> tips=new List<string>();
Random dice=new Random(1138);
Ledge on;
float endX,camX,camY,safeX,safeY,limitX,camBase,ledgeY;
int saveIndex,tipIndex;
void P(float l,float w,float h=420,string type="roof"){floors.Add(new Ledge(l,w,h,type));}
void Mark(float p){saves.Add(p);}
void Info(float p,string text){stops.Add(p);tips.Add(text);}
void Row(float p,float h,int n,float spacing=55){for(int i=0;i<n;i++)prizes.Add(new Prize(p+i*spacing,h,0));}
void Arc(float p,float y1,float y2,int n=5,float width=195,float height=94){
 for(int i=0;i<n;i++){float a=(i+1f)/(n+1);prizes.Add(new Prize(p+width*a,y1+(y2-y1)*a-height*4*a*(1-a)-40,0));}}
void Memory(int id,float p,float h){prizes.Add(new Prize(p,h,10+id));}
void Risk(float p,float h,string type,float offset=0){dangers.Add(new Hazard(p,h,type,offset));}
void JumpAt(params float[] at){jumps.AddRange(at);}
void Link(float l,float h,float h2){
 bridges.Add(l);float to=l+310;
 for(int i=1;i<=5;i++){float k=i/6f;prizes.Add(new Prize(l+k*310,h+(h2-h)*k-50-86*4*k*(1-k),0));}
}
void MakeLevel(){
floors.Clear();prizes.Clear();dangers.Clear();fx.Clear();pads.Clear();saves.Clear();bridges.Clear();jumps.Clear();stops.Clear();tips.Clear();
saveIndex=tipIndex=0;camX=camY=limitX=0;endX=1;safeX=145;safeY=420;on=null;
if(scene==4){
// Street: a tutorial, a choice of routes through an arcade, then a chase.
Info(0,"沿着金币起跳。这一局收齐 5 件回忆，才会看到完整结局。");
P(-100,775);Row(232,366,5,64);Arc(588,420,420);JumpAt(585);
P(804,805);Row(910,367,3);Risk(1175,420,"bill");Memory(0,1376,359);Arc(1064,420,420,4,230);
Info(876,"跳过红色账单，拾起那张发光的晚饭便签");
JumpAt(1050,1502);Arc(1516,420,366,4,200);
P(1715,426,366);Row(1840,305,4);Mark(1810);
Info(1610,"路灯会自动存档。上面的纸台好像有一把钥匙。");
P(2200,1510,444);P(2235,290,290,"paper");P(2612,245,215,"paper");P(2940,325,257,"paper");P(3370,225,325,"paper");
Arc(2074,366,290);Row(2285,234,4);Row(2660,160,2);Memory(1,2806,154);Row(2990,204,5);Row(3410,265,3);
Row(2270,399,5);Risk(2630,444,"stamp");Row(2770,392,4);Risk(3140,444,"clock");Row(3310,393,4);
JumpAt(2062,3030,3632);
P(3822,711,405);Arc(3630,444,405);Row(3925,350,4);Mark(3930);
Info(3820,"催款信追来了！踩上青色跳板，借力飞过长街");
pads.Add(4410);Arc(4410,405,339,7,326,221);
P(4675,498,339);Row(4815,281,4);
P(5290,343,420);P(5755,980,385);
Arc(5100,339,420);Arc(5565,420,385);
JumpAt(5090,5550,5980,6632);
Risk(6105,385,"slide",.48f);Arc(5980,385,385);Row(6360,328,5);
Mark(6310);Info(6250,"钟摆和回执会移动，留意它们的节奏");
P(6845,711,416);Risk(7135,416,"pend");Row(6940,361,3);Row(7320,363,3);Arc(6650,385,416);
P(7650,261,333,"paper");P(8005,460,280);P(8588,1050,376);
JumpAt(7475,7830,8350,8840);Row(7700,273,4);Row(8100,223,5);Arc(8360,280,376);
Risk(8970,376,"bill");Row(9160,322,5);endX=9440;
}
if(scene==5){
// Tower: climb, crumbling documents, suspended lifts, two spring launches.
P(-110,660);P(638,297,345,"paper");P(1020,290,264,"paper");P(1405,440,176);
Info(0,"向上攀登，跳上悬空的合约");Row(225,363,5);Arc(475,420,345);Arc(869,345,264);Arc(1240,264,176);
JumpAt(472,859,1230);Mark(1495);Row(1510,120,4);
Info(1420,"有裂纹的纸会碎，落脚后尽快起跳");
P(1920,210,155,"fragile");P(2230,201,104,"fragile");P(2533,246,45,"fragile");P(2880,580,0);
JumpAt(1765,2064,2367,2709);Row(1950,97,3);Row(2267,48,3);Row(2570,-10,4);
Mark(2980);Row(3005,-53,4);Info(2870,"青色跳板会自动把你弹向上一层");
pads.Add(3380);Arc(3380,0,-192,6,275,145);
P(3585,535,-192);Row(3720,-246,5);
Info(3670,"悬浮合约上下移动，等它靠近再跳");
P(4205,252,-255,"lift");P(4550,365,-311,"paper");
P(5010,850,-346);JumpAt(4030,4380,4825);Arc(4030,-192,-255);Row(4630,-366,4);
Row(5120,-399,5);Risk(5510,-346,"stamp",1.2f);Mark(5100);
P(5320,270,-462,"paper");P(5685,263,-555,"paper");Memory(2,5840,-611);
Info(5020,"跳上印章上方的窄台，找找那张公交票");
P(5960,405,-401);Row(6000,-457,5);
JumpAt(5760,6290,6665,6978);P(6455,272,-472,"fragile");P(6840,210,-508,"fragile");
P(7130,875,-583);Arc(6290,-401,-472);Row(6510,-525,3);Row(6875,-563,3);
Mark(7240);Info(7110,"房贷怪追上来了，跟着金币连跳！");
Risk(7580,-583,"clock");JumpAt(7450);pads.Add(7895);Arc(7895,-583,-749,7,280,157);
P(8100,335,-749,"paper");P(8520,280,-835,"paper");P(8900,1000,-930);
JumpAt(8364,8734);Row(8185,-805,4);Row(8580,-888,4);Row(8970,-980,8);endX=9525;
}
if(scene==9){
// Two people share one collision body. Each partner takes the lead once.
P(-100,1140);Info(0,"现在一起跑，两个人都能捡到金币");
Row(212,367,5);Risk(663,420,"slide");JumpAt(529,949);Arc(549,420,420);Arc(960,420,350);
P(1150,520,350);Row(1240,294,5);Link(1628,350,278);P(1888,915,278);
Info(1440,"断桥处靠近发光的手印，按 E 配合");
Mark(2010);Risk(2405,278,"clock");Arc(2290,278,278);
JumpAt(2275,2715,3082);P(2900,265,201,"fragile");Row(2945,147,4);
P(3275,1280,255);Mark(3415);Row(3380,199,4);Risk(3800,255,"pend");Risk(4210,255,"stamp",.9f);
P(3645,231,142,"paper");P(3960,230,65,"paper");Memory(3,4096,13);
Info(3310,"钟摆上面飘着一张电影票。按 E + 空格一起跳得更高。");Row(3680,86,3);Row(4340,200,3);
JumpAt(4490);P(4650,450,206);Link(5054,206,294);P(5315,786,294);
Row(5450,237,6);Mark(5460);Info(5280,"最后一件回忆，在碎纸台之后，跳高一点！");
Risk(5890,294,"bill");JumpAt(5748,6027,6380,6730);
P(6190,277,234,"fragile");P(6550,247,150,"paper");P(6895,1475,214);
Row(6255,180,3);Row(6595,94,3);Memory(4,6850,-40);Risk(7180,214,"stamp",.2f);Row(7360,161,8);endX=7890;
}
if(Run){on=floors[0];y=420;camBase=420;ledgeY=420;}
}
}
