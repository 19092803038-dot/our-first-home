using System;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

partial class Love {
    // chase is the advancing paper edge or reaching claw, in world coordinates.
    // The advance, contact and recoil all use this same position.
    float pursuitAge,pursuitSpeed,pursuitBack,pursuitBottom;
    const float ChaseSignal=1.07f;
    void ResetPursuit(){
        pursuitAge=pursuitSpeed=pursuitBack=0;
        pursuitBottom=420;chase=camX-95;
    }
    bool PursuitTick(float dt){
        if(scene!=4&&scene!=5)return false;
        bool tower=scene==5;
        if(pursuitAge==0){
            if(tower?x<7040:x<3930||!mid)return false;
            pursuitBottom=420;
        }
        pursuitAge+=dt;
        // The ink cloud surges up with a jump but doesn't mimic every camera bob.
        float lead=Smooth(1-(x-chase-24)/148);
        float aim=Mix(420,Math.Min(424,y+camY+(tower?82:36)),lead);
        pursuitBottom=Mix(pursuitBottom,aim,1-(float)Math.Exp(-dt*10));
        if(pursuitAge<ChaseSignal){chase=camX-95;return false;}
        if(pursuitBack>0){
            pursuitBack=Math.Max(0,pursuitBack-dt);
            chase-=dt*(240+286*Smooth(pursuitBack/.5f));return false;
        }
        // Catch up only while distant. Sprinting holds the pursuer at the
        // left of the screen; slowing down brings it naturally into reach.
        float distance=x-chase;
        float targetSpeed=(tower?231:208)+Math.Max(0,distance-(tower?114:161))*1.09f;
        float surge=Smooth((pursuitAge-ChaseSignal)/.82f);
        pursuitSpeed=Approach(pursuitSpeed,Math.Min(447,targetSpeed),dt*750);
        chase+=dt*(pursuitSpeed*surge+(1-surge)*Math.Max(0,speed));
        if(chase<x-21)return false;
        pursuitBack=.62f;pursuitSpeed=0;
        if(inv>0)return false;
        Burst(chase,y-61,cream,10);
        return true;
    }
    enum FoeKind { Ledger, Alarm, Mail, Abacus }
    enum FoeMood { Roam, Alert, Rush, Rest }
    class Foe {
        public FoeKind kind;
        public FoeMood mood;
        public float home,lo,hi,floor,p,h,age,step,facing,goal,launch,fromY,top,restX;
        public bool gone;
        public float Wake {get{return kind==FoeKind.Abacus?.55f:kind==FoeKind.Alarm?.68f:.69f;}}
        public float Width {get{return kind==FoeKind.Abacus?24:kind==FoeKind.Mail?26:22;}}
        public float Height {get{return kind==FoeKind.Abacus?44:kind==FoeKind.Mail?31:kind==FoeKind.Ledger?47:49;}}
        public void Reset(){
            p=home;h=floor-(kind==FoeKind.Mail?159:0);
            mood=FoeMood.Roam;age=0;step=home*.03f;facing=-1;top=h-Height;
        }
    }
    readonly List<Foe> flock=new List<Foe>();
    void PlaceFoe(FoeKind kind,float p,float floor,float radius){
        var tile=floors.Find(f=>f.Covers(p)&&f.baseY==floor);
        if(tile==null)return;
        float a=Math.Max(tile.left+32,p-radius),b=Math.Min(tile.left+tile.w-32,p+radius);
        foreach(float save in saves){
            if(save<p)a=Math.Max(a,save+105);
            else b=Math.Min(b,save-105);
        }
        if(a>=p||b<=p)return;
        var f1=new Foe{kind=kind,home=p,floor=floor,lo=a,hi=b};
        f1.Reset();flock.Add(f1);
    }
    bool readEnemy;
    void NewMobs(){
        flock.Clear();readEnemy=false;
        if(!Run)return;
        // Existing sliding clock markers select the roofs for the charge encounters.
        foreach(var o in dangers)if(o.type=="clock")PlaceFoe(FoeKind.Alarm,o.x,o.y,139);
        dangers.RemoveAll(o=>o.type=="clock");
        if(scene==4){
            PlaceFoe(FoeKind.Abacus,1987,366,82);
            PlaceFoe(FoeKind.Abacus,3526,444,104);
            PlaceFoe(FoeKind.Abacus,4970,339,122);
            PlaceFoe(FoeKind.Ledger,393,420,46);
            PlaceFoe(FoeKind.Ledger,2406,444,44);
            PlaceFoe(FoeKind.Mail,4280,405,103);
            PlaceFoe(FoeKind.Ledger,6472,385,45);
            PlaceFoe(FoeKind.Mail,8220,280,106);
            PlaceFoe(FoeKind.Alarm,9280,376,125);
        }
        if(scene==5){
            PlaceFoe(FoeKind.Abacus,1697,176,93);
            PlaceFoe(FoeKind.Abacus,5352,-346,100);
            PlaceFoe(FoeKind.Ledger,294,420,48);
            PlaceFoe(FoeKind.Mail,3236,0,109);
            PlaceFoe(FoeKind.Ledger,3825,-192,42);
            PlaceFoe(FoeKind.Ledger,6140,-401,38);
            PlaceFoe(FoeKind.Alarm,9310,-930,131);
        }
        if(scene==9){
            PlaceFoe(FoeKind.Abacus,2180,278,67);
            PlaceFoe(FoeKind.Abacus,5651,294,82);
            PlaceFoe(FoeKind.Abacus,7850,214,86);
            PlaceFoe(FoeKind.Ledger,311,420,48);
            PlaceFoe(FoeKind.Mail,1471,350,116);
            PlaceFoe(FoeKind.Mail,4920,206,104);
            PlaceFoe(FoeKind.Ledger,7570,214,49);
        }
    }
    void ResetMobs(){foreach(var foe in flock)if(!foe.gone)foe.Reset();}
    void FoeRest(Foe f){
        f.mood=FoeMood.Rest;f.age=0;f.restX=f.p;f.fromY=f.h;f.facing=-f.facing;
    }
    // The abacus nudges toward the player once, then commits to its displayed arc.
    const float CountAir=.395f,CountRise=70f,CountStun=.61f;
    float CountOffset(float u){return 4*CountRise*u*(1-u);}
    void FoeCount(Foe f,float dt){
        float old=f.p;
        if(f.mood==FoeMood.Roam){
            f.facing=x<f.p?-1:1;
            bool close=Math.Abs(f.p-x)<300 && Math.Abs(y-f.floor)<105 && inv<=0;
            if(close){
                f.mood=FoeMood.Alert;f.age=0;f.launch=f.p;
                f.goal=Math.Max(f.lo,Math.Min(f.hi,x+speed*.29f));
            }
        }else if(f.mood==FoeMood.Alert){
            if(f.age<.24f){
                f.p=Approach(f.p,Math.Max(f.lo,Math.Min(f.hi,x)),dt*78);
                f.goal=Approach(f.goal,Math.Max(f.lo,Math.Min(f.hi,x+speed*.32f)),dt*180);
            }
            if(f.age>=f.Wake){
                f.age=0;f.mood=FoeMood.Rush;f.launch=f.p;
                f.facing=f.goal<f.p?-1:1;
            }
        }else if(f.mood==FoeMood.Rush){
            float u=Sat(f.age/CountAir);
            f.h=f.floor-CountOffset(u);f.p=Mix(f.launch,f.goal,u);
            if(u>=1){FoeRest(f);Burst(f.p,f.floor-5,cream,5);}
        }else{
            // Recovery is both a visual and a collision state; walking through is safe.
            float u=Smooth((f.age-CountStun)/.81f);
            f.p=Mix(f.restX,f.home,u);
            if(f.age>CountStun+1.04f){f.age=0;f.mood=FoeMood.Roam;}
        }
        f.step+=Math.Abs(f.p-old)*.14f;
        float crouch=f.mood==FoeMood.Alert?Smooth(f.age/f.Wake):f.mood==FoeMood.Rest?1-Smooth(f.age/CountStun):0;
        f.top=f.h-f.Height+10*crouch;
    }
    void FoeAI(Foe f,float dt){
        f.age+=dt;if(f.kind==FoeKind.Abacus){FoeCount(f,dt);return;}
        float prev=f.p;
        bool mail=f.kind==FoeKind.Mail;
        if(f.kind==FoeKind.Ledger){
            float walk=Math.Abs(x-f.p)<145&&Math.Abs(y-f.floor)<90?98:62;
            f.p+=dt*f.facing*walk;
            if(f.p<=f.lo){f.p=f.lo;f.facing=1;}
            else if(f.p>=f.hi){f.p=f.hi;f.facing=-1;}
        }else if(f.mood==FoeMood.Roam){
            if(mail){
                f.p=f.home+19*Sin(f.age*2.34f);
                f.h=f.floor-163+9*Sin(f.age*4.93f);
            }
            f.facing=x<f.p?-1:1;
            if(Math.Abs(f.p-x)<(mail?303:281)&&y>f.floor-186&&y<f.floor+86&&inv<=0&&(!mail||x>f.lo-212)){
                f.mood=FoeMood.Alert;f.age=0;f.launch=f.p;f.fromY=f.h;
                f.goal=mail?Math.Max(f.lo,Math.Min(f.hi,x+speed*.81f)):f.facing<0?f.lo:f.hi;
            }
        }else if(f.mood==FoeMood.Alert){
            float u=Smooth(f.age/f.Wake);
            if(mail)f.h=f.fromY-12*u;
            else f.p=f.launch-12*f.facing*u;
            if(f.age>=f.Wake){f.age=0;f.mood=FoeMood.Rush;f.launch=f.p;f.fromY=f.h;}
        }else if(f.mood==FoeMood.Rush){
            if(mail){
                float u=Smooth(f.age/.26f);
                f.p=Mix(f.launch,f.goal,u);f.h=Mix(f.fromY,f.floor-6,u);
                if(f.age>.39f)FoeRest(f);
            }else{
                f.p=Approach(f.p,f.goal,dt*357);
                if(f.p==f.goal)FoeRest(f);
            }
        }else{
            float u=Smooth((f.age-.36f)/(mail?.49f:1.0f));
            f.p=Mix(f.restX,f.home,u);
            if(mail)f.h=Mix(f.fromY,f.floor-163,u);
            if(f.age>2.03f){f.mood=FoeMood.Roam;f.age=0;}
        }
        f.step+=Math.Abs(f.p-prev)*.13f;
        f.top=f.h-f.Height;
    }
    void MobTick(float dt){
        if(scene==4&&!readEnemy&&x>154){
            readEnemy=true;Hint("跳过小怪，或落在它头上得分。按住跳跃键可以弹得更高。");
        }
        foreach(var f in flock){
            if(f.gone||Math.Abs(x-f.home)>855)continue;
            float oldHead=f.top;
            FoeAI(f,dt);
            float dist=Math.Abs(x-f.p);
            if(dist>f.Width+(Duo?20:14))continue;
            float oldFeet=y-v*dt;
            if(on==null&&v>0&&oldFeet<=oldHead+16&&y>=f.top-4&&y<=f.top+20){
                f.gone=true;y=f.top;on=null;buffer=0;coyote=0;squash=.62f;
                bool hold=keys.Contains(Keys.Space)||keys.Contains(Keys.W)||keys.Contains(Keys.Up);
                v=hold?-570:-375;
                Points(f.p-28,f.top-82,f.kind==FoeKind.Ledger?100:f.kind==FoeKind.Alarm?150:f.kind==FoeKind.Abacus?250:200,"踩中");
                Burst(f.p,f.top,teal,13);Burst(f.p,f.h-12,gold,6);Sound(3);
                continue;
            }
            if(inv>0||dist>f.Width+8||y<=f.top+15||y-89>=f.h-6)continue;
            // The telegraphed dive strikes at the end of its path. Standing below a hovering envelope is safe.
            if(f.kind==FoeKind.Mail&&(f.mood==FoeMood.Alert||f.mood==FoeMood.Rest&&f.age>.32f||f.floor-f.h>69))continue;
            if(f.kind==FoeKind.Abacus&&f.mood==FoeMood.Rest&&f.age<CountStun)continue;
            Hit();return;
        }
    }
    const int FInk=0x40253a,FScarlet=0xb54051,FLit=0xffefba,FShadow=0x703747;
    void FoeFace(float blink,float squint){
        Wash("-16 -5 c -11 -12 12 -11 16 -5 l 14 5 l 9 9 l 5 6 l 1 9 l -4 6 l -9 9 l -14 5 z",0x382238,FInk,.9f);
        for(int side=-1;side<=1;side+=2){
            var eye=g.Save();g.ScaleTransform(side,Math.Max(.09f,1-blink));g.TranslateTransform(7,-1);g.RotateTransform(-squint*12);
            Wash("-5 1 l 6 -4 c 5 3 1 7 -5 1 z",0xffb34a,0xfc7650,.83f);
            Nib("-1 1 l 3 -1",FLit,1.69f);g.Restore(eye);
        }
    }
    void FoeBook(float walk,float wink){
        var st=g.Save();g.TranslateTransform(0,-26-2*Math.Abs(walk));g.RotateTransform(walk*4);
        Wash("-21 -20 l 13 -22 c 18 -22 23 -20 24 -16 l 23 16 c 23 22 20 23 13 23 l -21 22 z",FShadow,FInk,2);
        Wash("-24 -20 l 15 -21 l 17 17 l -22 20 z",0xffdb9c,FInk,1.4f);
        Nib("16 -18 l 16 15 l -20 18",0x985056,1);
        Wash("-24 -19 c -20 -24 -15 -22 -9 -22 l 11 -23 l 14 14 c 8 13 -10 17 -23 17 z",FScarlet,FInk,1.65f);
        Wash("12 -21 l 19 -19 l 22 -16 l 21 15 l 14 15 z",0x75364c,FInk,1);
        Nib("-21 -17 l 8 -19 l 10 11 l -19 14 z",0xf69c62,1.12f);
        Nib("-20 -15 l 7 -17",FLit,.91f);
        Nib("15 -12 l 21 -11",0xe89163,2);Nib("15 8 l 20 9",0xe89163,2);
        Wash("-12 15 l -5 15 l -5 28 l -9 24 l -13 28 z",0xe95f4e,FInk,1.18f);
        Wash("-15 -13 l 1 -15 l 2 -10 l -15 -8 z",0xffdb96,FInk,.78f);
        Nib("-12 -11 l -3 -12",0x915165,1.12f);
        g.TranslateTransform(-5,2);FoeFace(wink,.3f);g.Restore(st);
    }
    void FoeAlarm(float wink,float charge,bool fast){
        var st=g.Save();g.TranslateTransform(0,-24+charge*2);g.RotateTransform((fast?-12:0)+Sin(time*31)*charge*8);
        for(int j=-1;j<=1;j+=2){
            var bell=g.Save();g.ScaleTransform(j,1);
            Wash("5 -21 c 8 -35 24 -32 27 -20 c 28 -17 23 -11 21 -11 z",0xd6464b,FInk,1.91f);
            Nib("12 -26 c 16 -28 20 -26 22 -23",0xffb16c,2.3f);
            Nib("6 -22 l 24 -10",FInk,2.3f);g.Restore(bell);
        }
        BGL(0,-22,0,-29,4,FInk);BGL(-3,-28,3,-28,3,FLit);
        BGE(0,0,24,23,FInk);BGE(0,0,22,21,FScarlet);BGE(-1,-1,18,18,0xfcd29b);BGO(-1,-1,18,FInk,222,1.42f);
        for(int j=0;j<12;j++){
            float q=j*.5236f;BGL(-1+14*Sin(q),-1+14*Sin(q+1.57f),-1+16.7f*Sin(q),-1+16.7f*Sin(q+1.57f),j%3==0?2:1,FShadow);}
        BGL(0,0,11*Sin(time*(2+charge)),12*Sin(time*(2+charge)+1.57f),2.3f,FScarlet);
        BGL(0,0,-7,-9,2,FInk);
        g.TranslateTransform(-1,1);g.ScaleTransform(.92f,.88f);FoeFace(wink,charge);g.Restore(st);
    }
    void FoeLetter(float wink,float wing,float tilt){
        var st=g.Save();g.TranslateTransform(0,-16);g.RotateTransform(tilt);
        for(int j=-1;j<=1;j+=2){
            var s=g.Save();g.ScaleTransform(j,1);g.TranslateTransform(17,-1);g.RotateTransform(wing*34);
            Wash("1 -5 c 7 -12 18 -13 26 -16 c 25 -10 22 -7 19 -6 l 23 -6 c 22 -1 17 1 15 1 l 18 2 c 14 9 6 9 1 6 z",0xfab49a,FInk,1.4f);
            Nib("4 -3 c 10 -5 12 -7 19 -10",FLit,1.48f);
            Nib("11 0 l 17 -2",0xae666a,1);g.Restore(s);
        }
        Wash("-23 -14 l 21 -16 l 23 12 l -21 15 z",0xffe2b0,FInk,1.9f);
        Wash("-22 -13 l -2 1 l 20 -14 l 21 -11 l 0 6 l -22 -10 z",FScarlet,FInk,.9f);
        Nib("-20 13 l -6 0",0xb7786d,1.3f);Nib("20 10 l 7 -1",0xb7786d,1.3f);
        Wash("8 -13 l 18 -13 l 18 -6 l 9 -6 z",FScarlet,FShadow,1);
        Nib("10 -11 l 16 -9",FLit,1);
        g.TranslateTransform(-2,1);FoeFace(wink,1);g.Restore(st);
    }
    void FoeAbacus(Foe f,float walk,float blink,float q,bool rush){
        float leap=rush?Sat(f.age/CountAir):0,stun=f.mood==FoeMood.Rest?1-Smooth(f.age/CountStun):0;
        float hop=rush?Sin(leap*3.14159f):0;
        if(stun>.04f){
            for(int k=0;k<3;k++){
                float angle=time*6+k*2.094f;
                Star(23*Sin(angle),-54+12*stun+6*Sin(angle+1.57f),4.4f*stun,cream);
            }
        }
        var body=g.Save();
        g.ScaleTransform(1+.12f*(stun+q)-hop*.06f,1-.24f*(stun+q)+hop*.08f);
        g.TranslateTransform(0,-23-Math.Abs(walk)*1.4f);
        g.RotateTransform(3*walk+5*q*Sin(time*38)+hop*(leap-.5f)*62);
        // Red silk good-luck tassel catches up to the jump a little late.
        var silk=g.Save();g.TranslateTransform(24,-10);g.RotateTransform(-25-19*Sin(time*4+walk)-hop*39);
        Nib("0 0 c 7 6 -4 10 1 14",FInk,2.3f);
        BGE(1,13,4,4,FInk);BGE(1,13,2.9f,2.9f,0xe15b50);
        Wash("0 16 l 4 16 l 9 28 l 5 27 l 4 29 l -2 28 z",FScarlet,FInk,1.3f);
        Nib("2 18 l 4 24",0xffaf66,1.2f);g.Restore(silk);
        Wash("-26 -19 l 22 -20 l 28 -15 l 29 16 l 24 21 l -23 21 l -27 17 z",0x694043,FInk,1.9f);
        Wash("-27 -19 l 24 -20 l 24 17 l -26 18 z",0xb96640,FInk,1.65f);
        Nib("-25 -17 l 21 -18",0xffb668,1.34f);
        Wash("-22 -15 l 19 -15 l 19 13 l -22 14 z",0x4a2837,FInk,1.2f);
        for(int j=0;j<5;j++){
            float u=-18+j*8.4f,shift=2.1f*Sin(time*5+j*1.2f+leap*5)+q*1.3f;
            BGL(u,-14,u,13,1.3f,0xd3965d);
            for(int k=0;k<3;k++){
                float h=k==0?-10+shift*.65f:k==1?6+shift*.6f:10+shift*.6f;
                BGE(u,h,3.95f,2.5f,FInk);BGE(u,h-.2f,3.52f,1.97f,(k+j)%3==0?0xdf5543:0xe59442);
                BGL(u-1.3f,h-.8f,u+.8f,h-.95f,.88f,FLit);
            }
        }
        Nib("-22 -4 l 18 -4",0xf7b263,1.75f);
        for(int j=-1;j<=1;j+=2){BGE(j*23-1,-17,1.3f,1.3f,FLit);BGE(j*23-1,15,1.3f,1.3f,FLit);}
        g.TranslateTransform(-3,0);g.ScaleTransform(.87f,.84f);
        FoeFace(Math.Max(blink,stun),q);g.Restore(body);
    }
    void DrawMobs(){
        foreach(var f in flock){
            if(f.gone||f.p<camX-90||f.p>camX+1100)continue;
            bool abacus=f.kind==FoeKind.Abacus,mail=f.kind==FoeKind.Mail,alert=f.mood==FoeMood.Alert,rush=f.mood==FoeMood.Rush;
            float q=alert?Sat(f.age/f.Wake):0,walk=Sin(f.step),blink=Sat(1-Math.Abs((time+f.home*.127f)%3.81f-.12f)*13);
            if(f.mood==FoeMood.Rest&&f.age<.35f)blink=.98f;
            var st=g.Save();
            BGE(f.p,f.floor,mail?16:24,3.5f,0x2c1530,85);
            if(alert){
                for(int j=1;j<11;j++){
                    float u=j*.089f;
                    BGE(Mix(f.p,f.goal,u),Mix(f.h-15,f.floor-9,u)-(abacus?CountOffset(u):0),1.65f,1.65f,abacus?0xffb45f:0xff6e5b,224);
                }
                BGE(f.goal,f.floor-3,18+q*8,3,0xff5f4e,211);
                float z=f.top-24+2*Sin(time*18);
                BGE(f.p,z,10,11,FInk);BGE(f.p,z,8.4f,9.5f,0xd84541);
                BGL(f.p,z-5,f.p,z+.6f,2.8f,FLit);BGE(f.p,z+4,1.6f,1.6f,FLit);
            }
            g.TranslateTransform(f.p,f.h);g.ScaleTransform(-f.facing,1);
            if(!mail){
                for(int j=-1;j<=1;j+=2){
                    float u=j*11+5*walk*j,k=-3.5f-Math.Max(0,Sin(f.step+1.57f)*j)*5;
                    BGL(j*10,-11,u,k,5,FInk);BGE(u-2,k,6,3.6f,FInk);BGE(u-4,k-1,2,1.1f,0xcd8769);
                }
                if(rush)for(int j=0;j<3;j++)BGL(23,-12-j*8,38+j*6,-12-j*8,1.4f,0xffdc99,190);
                if(abacus)FoeAbacus(f,walk,blink,q,rush);else if(f.kind==FoeKind.Ledger)FoeBook(walk,blink);else FoeAlarm(blink,q,rush);
            }else FoeLetter(blink,Sin(time*(rush?30:17)),rush?-18:5*Sin(time*2.4f));
            g.Restore(st);
        }
    }
}



