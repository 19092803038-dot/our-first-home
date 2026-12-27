using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Love {
    // Every joint action continues to use one collision body. Changing the lead
    // trades a short guard for a slow descent without moving the collision box.
    bool sheLeads;
    float brake,leadMix,guardTime,guardCooldown,guardFlash,panicTime,hugTime,burstJump,glide,glideUsed,teamLastSpeed;
    float rescueGrace,rescueCooldown,rescueFlight,rescueStartX,rescueStartY,rescueEndX,rescueEndY;
    float pulseAt,alarmClock;
    int alarmIndex;
    bool reacted;
    Ledge lastSolid;
    float lastFoot;
    readonly float[] teamAlarms={888,4034,7312};
    readonly float[] teamFloors={420,65,214};
    readonly bool[] spentAlarm=new bool[3];
    protected override bool IsInputKey(Keys keyData){
        return (keyData&Keys.KeyCode)==Keys.Tab||base.IsInputKey(keyData);
    }
    bool TeamAvailable{get{return scene==9||scene==8&&task==2;}}
    bool TeamJumpHeld{get{return keys.Contains(Keys.Space)||keys.Contains(Keys.W)||keys.Contains(Keys.Up);}}
    bool TeamFloor{get{return scene==9?on!=null:y>=432.95f&&v==0;}}
    void TeamReset(){
        sheLeads=false;leadMix=brake=guardTime=guardCooldown=guardFlash=panicTime=hugTime=burstJump=glide=glideUsed=teamLastSpeed=0;
        rescueGrace=rescueFlight=rescueCooldown=0;lastSolid=null;lastFoot=x;
        alarmIndex=-1;alarmClock=pulseAt=0;reacted=false;Array.Clear(spentAlarm,0,spentAlarm.Length);
    }
    bool TeamPress(Keys k){
        if(!TeamAvailable||talk.Count>0||anim>0||LastActive)return false;
        if(k==Keys.Tab){
            if(hugTime>0||Gale||rescueFlight>0)return true;
            sheLeads=!sheLeads;guardTime=0;Sound(0);Burst(x,y-67,sheLeads?pink:teal,6);
            Hint(sheLeads?"她领跑   ·   下落时按住空格，借风滑翔":"他领跑   ·   攻击来临前按 G，替她挡一次");
            until=time+1.9f;return true;
        }
        if(k==Keys.G){
            if(Gale||rescueFlight>0)return true;
            if(sheLeads){Hint("按 Tab 让他领跑，就能按 G 抵挡。");until=time+1.5f;}
            else if(guardCooldown<=0&&hugTime<=0){
                guardTime=1.34f;guardCooldown=6;Sound(3);Burst(x,y-60,teal,7);
            }
            return true;
        }
        if(k==Keys.F){
            if(panicTime<=0){Hint("慌乱时，两人站稳再按 F 拥抱。");until=time+1.4f;return true;}
            if(!TeamFloor||Gale||WindLoose||rescueFlight>0)return true;
            panicTime=0;hugTime=.62f;speed=buffer=0;
            Sound(3);Burst(x,y-81,pink,14);Hint("我在这里，慢慢呼吸。");until=time+1.75f;
            return true;
        }
        if((k==Keys.E||k==Keys.Enter)&&scene==9&&on==null&&rescueFlight<=0&&rescueCooldown<=0&&lastSolid!=null&&v>0&&y>ledgeY+24){
            BeginRescue();return true;
        }
        return false;
    }
    float TeamJump(){
        if(TeamAvailable&&GripKey&&!Gale&&!WindLoose&&panicTime<=0){
            burstJump=.71f;Sound(3);Burst(x,y-30,pink,12);return -774;
        }
        return -648;
    }
    float TeamGravity(){
        if(TeamAvailable&&glide>.01f&&v>0){
            // Holding a lifted skirt catches the air only on descent.
            return Mix(1480,Math.Max(-2700,Math.Min(530,(138-v)*12)),glide);
        }
        return 1480;
    }
    void GuardBreak(){
        guardTime=panicTime=0;guardFlash=.51f;
        Sound(3);Burst(x,y-62,teal,18);inv=Math.Max(inv,.64f);
        Hint("挡住了！");until=time+1.07f;
    }
    bool TeamHit(bool fall){
        if(!TeamAvailable)return false;
        if(fall){
            if(rescueFlight>0)return true;
            if(scene==9&&rescueCooldown<=0&&lastSolid!=null&&lastFoot>=limitX&&GripKey){BeginRescue();return true;}
            panicTime=glide=glideUsed=rescueGrace=0;lastSolid=null;return false;
        }
        // A paper shield cannot substitute for holding hands in the gale.
        if(guardTime>0&&!WindLoose&&!Gale&&!sheLeads){GuardBreak();return true;}
        return false;
    }
    void BeginRescue(){
        rescueStartX=x;rescueStartY=y;
        rescueEndX=lastFoot;rescueEndY=lastSolid.y;
        rescueFlight=.53f;rescueCooldown=6.5f;rescueGrace=0;speed=v=buffer=glide=0;
        inv=Math.Max(inv,1.05f);Sound(3);Burst(x,y-38,gold,14);Hint("抓住了，别松手！");until=time+1.4f;
    }
    bool TeamTick(float dt){
        float now=Math.Abs(speed);
        brake=Math.Max(0,brake-dt*4.3f);
        if(teamLastSpeed>105&&now<teamLastSpeed-2450*dt&&Math.Abs(v)<1&&run>.38f)
            brake=Math.Max(brake,.41f+.47f*Sat((teamLastSpeed-100)/175));
        teamLastSpeed=now;
        if(!TeamAvailable)return false;
        leadMix=Approach(leadMix,sheLeads?1:0,dt*3.5f);
        guardCooldown=Math.Max(0,guardCooldown-dt);guardTime=Math.Max(0,guardTime-dt);
        guardFlash=Math.Max(0,guardFlash-dt);burstJump=Math.Max(0,burstJump-dt);
        rescueCooldown=Math.Max(0,rescueCooldown-dt);
        panicTime=Math.Max(0,panicTime-dt);hugTime=Math.Max(0,hugTime-dt);
        if(panicTime>0){combo=0;comboLeft=0;}
        if(Gale){guardTime=hugTime=glide=0;}
        if(scene==9){
            if(on!=null){rescueGrace=0;}
            if(on!=null&&!on.Gone&&on.type=="roof"&&on.w>=133){
                lastSolid=on;lastFoot=Math.Max(on.left+58,Math.Min(on.left+on.w-58,x));
                lastFoot=Math.Max(limitX,lastFoot);rescueGrace=0;
            }
            if(lastFoot<limitX||lastSolid!=null&&lastSolid.Gone)lastSolid=null;
            if(rescueFlight>0){
                rescueFlight=Math.Max(0,rescueFlight-dt);
                float z=1-rescueFlight/.53f;
                x=Mix(rescueStartX,rescueEndX,Smooth(z));y=Mix(rescueStartY,rescueEndY,Smooth(z))-89*Sin(z*3.141593f);
                air=1;run=0;
                if(rescueFlight==0){on=lastSolid;ledgeY=y=rescueEndY;x=rescueEndX;air=0;squash=.83f;v=0;}
                return true;
            }
            if(on==null&&lastSolid!=null&&v>0&&y>ledgeY+105&&rescueCooldown<=0){
                if(GripKey){BeginRescue();return true;}
                if(rescueGrace<.43f){rescueGrace+=dt;air=1;return true;}
            }
            TeamFearTick(dt);
            if(hugTime>0){run=Approach(run,0,dt*15);buffer=0;return true;}
        }
        if(TeamFloor){glideUsed=0;glide=0;}
        bool fly=sheLeads&&TeamJumpHeld&&v>5&&!TeamFloor&&glideUsed<.86f&&!Gale&&panicTime<=0;
        if(fly)glideUsed+=dt;
        glide=Approach(glide,fly?1:0,dt*11);
        return false;
    }
    void TeamFearTick(float dt){
        if(alarmIndex<0){
            for(int i=0;i<teamAlarms.Length;i++){
                float k=teamAlarms[i]-x;
                if(spentAlarm[i]||k>249||k< -40||Math.Abs(y-teamFloors[i])>155)continue;
                if(i==1&&y>155)continue;
                alarmIndex=i;alarmClock=0;reacted=false;spentAlarm[i]=true;
                Sound(5);break;
            }
        }
        if(alarmIndex<0)return;
        alarmClock+=dt;
        float h=teamFloors[alarmIndex];pulseAt=teamAlarms[alarmIndex]-Math.Max(0,alarmClock-.74f)*220;
        if(!reacted&&alarmClock>.74f&&Math.Abs(pulseAt-x)<50&&y>h-47&&y<h+36){
            reacted=true;
            if(guardTime>0&&!sheLeads){GuardBreak();Points(x,y-146,80,"安心");}
            else if(inv<=0){
                panicTime=5.7f;combo=0;comboLeft=0;Sound(2);Burst(x,y-108,BGC(0xbc88e0),9);
                Hint("心慌了，连拾中断。站稳按 F 拥抱安抚。");
            }
        }
        if(alarmClock>2.22f||reacted)alarmIndex=-1;
    }
    void DrawTeamHazards(){
        if(scene!=9)return;
        for(int i=0;i<teamAlarms.Length;i++){
            float p=teamAlarms[i],h=teamFloors[i];bool awake=alarmIndex==i;
            if(p<camX-50||p>camX+1100||spentAlarm[i]&&!awake)continue;
            float up=5*Sin(time*3.9f+i);
            var s=g.Save();g.TranslateTransform(p,h-81+up);
            float grow=awake?1+.12f*Sin(alarmClock*13):1;
            g.ScaleTransform(grow,grow);
            Glow(0,-7,47,BGC(0x9971ce));
            Wash("-25 4 c -39 -4 -29 -20 -20 -18 c -17 -30 -4 -29 -1 -23 c 9 -35 24 -25 22 -14 c 35 -13 34 8 22 9 c 14 24 6 13 0 17 l -9 24 l -7 15 c -22 19 -25 10 -25 4 z",0x553655,0xeabede,1.5f);
            Nib("-23 -11 c -19 -10 -14 -16 -11 -20",0xb07ca7,1.9f);
            Nib("-17 -6 l -7 -2 l -11 1",0xffdd94,2);
            Nib("11 -6 l 3 -2 l 7 1",0xffdd94,2);
            Nib("-8 8 l -5 5 l -2 8 l 2 5 l 5 8",0xeeb0c0,1.4f);
            if(awake&&alarmClock<.74f){
                Txt("!",-1,-61,24,gold,true);
                for(int k=0;k<3;k++)Stroke(16+k*6,-26,21+k*8,-34+k*3,1.5f,gold);
            }
            g.Restore(s);
            if(!awake)continue;
            if(alarmClock<=.74f){
                for(int k=0;k<8;k++)Stroke(p-34*k,h-7,p-34*k-21,h-7,2.6f,BGC(0xffb097,199));
                Stroke(p,h-3,p-(alarmClock/.74f)*242,h-3,3,gold);
            }else{
                var w=g.Save();g.TranslateTransform(pulseAt,h-18);Glow(0,-1,39,BGC(0xe691b7));
                for(int k=0;k<3;k++){
                    float r=8+k*10;
                    using(var pn=new Pen(BGC(0xffabc9,255-k*42),3.1f))g.DrawArc(pn,-r,-r,r*2,r*2,128,104);
                }
                Wash("-4 -10 l 6 -10 l 3 0 l -2 1 z",0xff9a75,0x703546,.8f);Dot(0,6,2.7f,2.7f,cream);g.Restore(w);
            }
        }
    }
    bool TeamActors(){
        if(!TeamAvailable||scene==8&&talk.Count>0)return false;
        float cx=x,cy=y,dy=0;
        bool link=anim>0&&task==0;
        float z=Smooth(leadMix);
        if(link){
            float u=Sat(1-anim/1.25f),p=Gate()+310,h=PathY(p);
            float fade=Sin(3.14159f*u),progress=Smooth(u),push=help==0?1:-1;
            cx=Mix(x,p,progress)+push*fade*2;cy=Mix(y,h,progress)-111*fade;dy=-push*4*fade;
        }
        float embrace=Sin(3.14159f*Sat(hugTime/.62f));
        float side=(1-z*2)*(27+windGap)*(1-.47f*embrace);
        float mx=cx+side,fx0=cx-side;
        float crossover=Sin(z*3.14159f);
        float my=cy+dy-15*crossover*(sheLeads?0:1);
        float fy=cy-dy-15*crossover*(sheLeads?1:0);
        float ax=WindLoose?-999:cx,ay=(my+fy)*.5f-61+Sin(time*5)*.45f-embrace*15;
        float strideRun=link?.9f:run,flight=link?1:air;
        int lookM=hugTime>0?(side>0?-1:1):dir,lookF=hugTime>0?-lookM:dir;
        if(glide>.13f){
            for(int j=0;j<5;j++){
                float px=cx-dir*(62+31*((time*2+.36f*j)%1)),py=cy-24-j*21;
                using(var pn=new Pen(BGC(0xffecd1,(int)(glide*146)),1.65f))
                    g.DrawBezier(pn,px,py,px+dir*7,py+6,px+dir*22,py-5,px+dir*38,py-8);
            }
        }
        if(guardTime>0||guardFlash>0){
            float r=83+18*Smooth(guardFlash/.5f);
            Glow(cx,cy-65,r,teal);
            using(var border=new Pen(BGC(0xb6faec,209),2.07f))g.DrawEllipse(border,cx-r,cy-65-r,r*2,r*2);
            for(int i=0;i<5;i++){float a=i*1.2566f+time*1.84f;Star(cx+Sin(a)*r,cy-65+Sin(a+1.571f)*r,4,cream);}
        }
        if(burstJump>0){
            for(int i=0;i<4;i++){
                float q=(time*1.9f+i*.25f)%1;
                HeartSymbol(cx-29+i*18,cy+q*43,6*(1-q)+1,pink,rose);
            }
        }
        Actor("f",fx0,fy,lookF,strideRun,stride+.12f,flight,v,squash,ax,ay);
        Actor("m",mx,my,lookM,strideRun,stride,flight,v,squash,ax,ay);
        if(!WindLoose){Glow(ax,ay,link||steady||hugTime>0?38:15,gold);Star(ax,ay,link?9:4,cream);}
        if(hugTime>0)HeartSymbol(cx,cy-152,10+embrace*6,pink,cream);
        if(panicTime>0){
            for(int i=0;i<3;i++){float a=time*7+i*2.094f;
                Star(cx+34*Sin(a),cy-150+6*Sin(a+1.57f),4.5f,BGC(0xf2a5da));}
        }
        if(rescueFlight>0){
            for(int i=0;i<7;i++){
                float q=i/7f;Star(Mix(cx,rescueEndX,q),Mix(cy,rescueEndY,q)-56-37*Sin(q*3.14159f),3,gold);}
        }
        return true;
    }
    void TeamHud(){
        if(!TeamAvailable||talk.Count>0||Defeated||LastActive||anim>0)return;
        if(scene==8&&(Gale||Skill==4||clock>Period-.41f&&both[(wave+1)%both.Length]==4))return;
        bool urgent=scene==9&&rescueGrace>0&&on==null&&rescueFlight<=0&&rescueCooldown<=0;
        string label=sheLeads?"她领跑   ·   按住空格滑翔":"他领跑   ·   "+(guardTime>0?"守护中":guardCooldown>0?"G 冷却 "+Math.Ceiling(guardCooldown)+" 秒":"G 抵挡");
        if(urgent)label="快按 E ！   抓住我的手";
        else if(panicTime>0)label="慌乱   ·   落地按 F 拥抱";
        else if(alarmIndex>=0&&alarmClock<.93f)label="焦虑袭来   ·   跳过声波";
        else if(rescueFlight>0)label="抓紧我！";
        else if(hugTime>0)label="一起深呼吸";
        float l=scene==9?26:316,w=scene==9?486:291;
        Scrap(l,77,w,34,urgent||panicTime>0?BGC(0x843753,240):BGC(0x39293f,221),true);
        Txt(label,l+12,83,14,cream);
        if(scene==9)Txt("Tab 换人    E + 空格 默契跳    坠落按 E",l+219,84,13,gold);
        else Txt("Tab 换人",l+219,84,13,gold);
    }
}


