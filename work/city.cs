using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
partial class Love{
    Random CTR;
    float CTRand(float low,float hi){return low+(hi-low)*(float)CTR.NextDouble();}
    static float CTLimit(float f){return Math.Max(0,Math.Min(1,f));}
    static int CTMix(int a,int b,float f){
        f=CTLimit(f);
        return ((int)(((a>>16)&255)*(1-f)+((b>>16)&255)*f)<<16)|((int)(((a>>8)&255)*(1-f)+((b>>8)&255)*f)<<8)|(int)((a&255)*(1-f)+(b&255)*f);
    }
    // Layered pigment field. Low frequencies model the bank of clouds, fine ones make their ragged edges.
    float[] CTWash(int seed){
        var rng=new Random(seed);float[] a=new float[1000*560];float weight=.58f;
        for(int cell=256;cell>=2;cell>>=1){
            int ch=Math.Max(1,cell*5/12),cols=1000/cell+2,rows=560/ch+2;
            var n=new float[rows*cols];for(int k=0;k<n.Length;k++)n[k]=(float)(rng.NextDouble()*2-1)*weight;
            var w=new float[1000];var off=new int[1000];
            for(int i=0;i<1000;i++){float t=(i%cell)/(float)cell;w[i]=t*t*(3-2*t);off[i]=i/cell;}
            for(int y=0;y<560;y++){
                float u=(y%ch)/(float)ch;u=u*u*(3-2*u);int j=(y/ch)*cols;
                for(int x=0;x<1000;x++){
                    int p=off[x]+j;float v=n[p]+(n[p+1]-n[p])*w[x],z=n[p+cols]+(n[p+cols+1]-n[p+cols])*w[x];
                    a[y*1000+x]+=v+(z-v)*u;
                }
            }
            weight*=.71f;
        }
        return a;
    }
    void CTSky(int key){
        bool a=key==4,b=key==5;int zen=a?0x524f80:b?0x292944:0x1e1c3e,mid=a?0xdc9c9e:b?0x93869f:0x93556f,
            edge=a?0xffddb0:b?0xffdaa9:0xf69172,shade=a?0x645982:b?0x4e4b6a:0x432646,lit=a?0xffcbac:b?0xffddb7:0xff8c7c;
        float sx=a?581:b?664:456,sy=a?193:b?219:163;
        var grain=CTWash(533+key);var data=new int[560000];int opaque=unchecked((int)0xff000000);
        for(int j=0;j<560;j++){
            float depth=j/397f;
            int sky=depth<.5f?CTMix(zen,mid,depth*2):CTMix(mid,edge,(depth-.5f)*2);
            for(int i=0;i<1000;i++){
                float x=i-sx,y=j-sy,r=(float)Math.Sqrt(x*x+y*y);
                float n=grain[j*1000+i];float d=CTLimit(1-r/410);
                int c0=CTMix(sky,lit,d*d*1.08f);
                float cloud=n+.35f*(1-d)-.18f+.12f*BGSin(j*.074f+i*.0028f);
                int tone=CTMix(shade,lit,CTLimit(1-cloud*2.6f)*.79f+depth*.37f);
                int c1=CTMix(c0,tone,CTLimit((cloud+.02f)*5)*.79f);
                c1=CTMix(c1,0xffecc0,d*d*d*(a?.84f:b?.77f:.51f));
                if(key==6&&r<80.8f||key==4&&r<38)
                    c1=CTMix(c1,CTMix(0xffc9a0,0xfff6ce,.73f+n*.69f-y*.0029f),CTLimit((a?38:80.8f)-r));
                data[j*1000+i]=opaque|c1;
            }
        }
        using(var bitmap=new Bitmap(1000,560,PixelFormat.Format32bppPArgb)){
            var mem=bitmap.LockBits(new Rectangle(0,0,1000,560),ImageLockMode.WriteOnly,bitmap.PixelFormat);
            Marshal.Copy(data,0,mem.Scan0,data.Length);bitmap.UnlockBits(mem);
            var save=g.Save();g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
            g.DrawImage(bitmap,0,0,1000,560);g.Restore(save);
        }
        if(key==6){
            for(int k=0;k<48;k++){
                float r=CTRand(5,65),ang=CTRand(0,6.28f),v=CTRand(.3f,7);
                BGE(sx+r*BGSin(ang),sy+r*BGSin(ang+1.57f),v,v*.9f,0xe18274,CTR.Next(8,24));
            }
            BGO(sx,sy,80.3f,0xffedbc,178,1.2f);
        }
        for(int k=0;k<96;k++){
            float xx=CTRand(0,1000),yy=CTRand(0,230),rr=CTRand(.27f,1.13f);
            BGE(xx,yy,rr,rr,0xfff9c8,CTR.Next(76,212));
            if(k%12==1){BGL(xx-4,yy,xx+4,yy,.6f,0xfff7ce,120);BGL(xx,yy-4,xx,yy+4,.65f,0xfff7ce,166);}
        }
        for(int k=0;k<52;k++){
            float px=CTRand(-120,1010),py=CTRand(79,353),w=CTRand(37,220),h=CTRand(1,7);
            BGQ(k%3==0?shade:lit,CTR.Next(22,68),px,py,px+w*.2f,py+h,px+w*.6f,py-h*2,px+w,py-h,px+w*.8f,py,px+w*.3f,py+h,px,py);
        }
    }
    void CTLine(float x,float y,float u,float v,float w,int col,int alpha=220){
        BGU(col,alpha,w,x,y,x+(u-x)*.29f+CTRand(-.8f,.8f),y+(v-y)*.32f+CTRand(-.8f,.8f),x+(u-x)*.66f+CTRand(-.8f,.8f),y+(v-y)*.72f+CTRand(-.8f,.8f),u,v);
    }
    void CTHaze(float t,float bottom,int col,int a){
        using(var wash=new LinearGradientBrush(new RectangleF(0,t-1,1000,bottom-t+2),BGC(col,0),BGC(col,a),90))g.FillRectangle(wash,0,t,1000,bottom-t);
    }
    void CTTown(int key,int band,float line,float depth,int c,int rim){
        for(float at=-24;at<1010;){
            float w=CTRand(18,49)*depth,v=line-CTRand(0,90)*depth-23*Math.Abs(BGSin(at*.016f)),sh=CTRand(0,6),dx=w*CTRand(.18f,.47f);
            int wall=CTMix(c,rim,CTRand(0,.17f)),flank=CTMix(c,rim,CTRand(.21f,.49f));
            BGP(wall,255,at,v,at+w,v-sh,at+w,560,at,560);
            BGP(flank,255,at+w-dx,v-sh,at+w,v-sh+2,at+w,560,at+w-dx,560);
            CTLine(at,v,at+w-dx,v-sh,.9f,rim,119);
            int n=CTR.Next(1,4);
            for(int h=0;h<n;h++){
                float t=CTRand(0,w*.7f),p=CTRand(3,16)*depth;
                BGR(at+t,v-1-p,w*.21f,p+3,wall);
                if(h==0&&band>0)CTLine(at+t,v-1-p,at+t-.4f,v-19-p,1,wall);
            }
            if(band>0)for(int k=0;k<12;k++){
                float a=at+CTRand(2,w-dx-3),b=v+CTRand(8,105);
                BGR(a,b,CTRand(1,3)*depth,CTRand(1,6)*depth,CTR.Next(4)==0?0xffdf9b:rim,CTR.Next(60,165));
            }
            at+=w-1;
        }
    }
    void CTRail(float x,float y,float w,float slope,float h,int c,int light){
        CTLine(x,y,x+w,y+slope,1.3f,c);CTLine(x,y-h,x+w,y-h+slope,1.6f,c);
        for(float j=0;j<=w;j+=8){
            float yy=y+slope*j/w;CTLine(x+j,yy,x+j,yy-h,.9f,c);
        }
        CTLine(x+.5f,y-h+1,x+w,y-h+slope+1,.6f,light,161);
    }
    void CTAerial(float a,float b,float h,int c){
        CTLine(a,b,a+1,b-h,1.45f,c);
        for(int j=0;j<2;j++){
            float yy=b-h+j*h*.28f;CTLine(a-15,yy+1,a+13,yy-1,1.4f,c);
            for(int z=0;z<4;z++)CTLine(a-11+z*7,yy-2,a-10+z*7,yy+3,.83f,c);
        }
    }
    void CTBlock(float px,float py,float sc,bool left,int key){
        var st=g.Save();g.TranslateTransform(px,py);g.ScaleTransform(left?sc:-sc,sc);
        int ink=key==4?0x4a405c:0x30233c,body=key==4?0x736581:0x503451,
          edge=key==4?0xffc792:0xef8070,shadow=key==4?0x594e6b:0x40273f,lit=key==4?0xffdfac:0xffc194;
        // A worn apartment facade, balconies, antennae, laundry, drain pipes and a roof tank.
        BGP(ink,255,-6,2,133,-12,184,15,192,461,-12,461);
        BGP(body,255,0,7,129,-5,126,461,-12,461);
        BGP(CTMix(body,edge,.35f),255,131,-7,181,16,190,458,129,458);
        BGP(shadow,255,4,-4,5,-38,41,-42,59,-29,60,-7);
        BGP(body,255,42,-40,56,-31,58,-8,42,-11);
        CTLine(5,-38,43,-42,1.5f,edge,130);CTAerial(35,-42,32,ink);
        int variant=((int)Math.Abs(px+py))%4;
        if(variant==2||variant==0){
            BGP(shadow,255,82,-9,85,-21,114,-24,121,-13,119,-9);
            BGP(ink,245,89,-17,86,-31,91,-32,106,-18);
            BGE(91,-31,13,5,body);BGL(79,-32,101,-31,1,edge,215);
            CTAerial(127,-11,51,ink);CTLine(129,-17,113,-15,1.4f,ink);
        }else{
        BGR(73,-45,33,37,shadow);BGE(89,-45,16.5f,5,body);BGE(89,-10,16.5f,5,shadow);
        for(int h=0;h<5;h++)BGL(78+h*6,-40,78+h*6,-11,1.5f,ink,120);
        for(int h=0;h<2;h++)BGU(ink,240,2,73,-36+h*18,84,-32+h*18,95,-32+h*18,106,-36+h*18);
        CTLine(102,-43,102,-10,2,edge,147);}CTRail(61,-5,68,-6,13,ink,edge);
        BGP(ink,255,-9,0,132,-14,188,11,187,18,131,-7,-10,8);
        CTLine(-9,-1,132,-14,1.6f,edge,152);CTLine(133,-14,188,11,2,edge);
        CTLine(160,6,167,426,6,ink,197);CTLine(162,6,169,426,1.8f,edge,195);
        for(int h=0;h<5;h++){
            float y=17+h*64;
            for(int i=0;i<3;i++){
                float x=7+39*i,q=y-x*.09f;
                BGP(ink,255,x,q,x+29,q-3,x+29,q+36,x,q+39);
                int window=CTR.Next(4)==0?lit:CTMix(body,edge,CTRand(.08f,.36f));
                BGP(window,197,x+3,q+3,x+26,q,x+26,q+33,x+3,q+36);
                BGP(shadow,113,x+3,q+3,x+26,q,x+26,q+6,x+12,q+10,x+6,q+36,x+3,q+36);
                CTLine(x+14,q,x+14,q+36,1.5f,ink);CTLine(x+1,q+12,x+26,q+9,1.6f,ink);
                CTLine(x-3,q+39,x+32,q+36,3,shadow);CTLine(x-3,q+38,x+32,q+35,1.5f,edge,148);
                if(window==lit){BGE(x+15,q+18,28,28,lit,20);BGE(x+15,q+18,21,24,lit,18);}
            }
            CTLine(129,y+39,183,y+50,4,shadow);
            CTLine(113,y+4,113,y+63,4,shadow);
            if((h+variant)%3!=2){
                BGP(shadow,241,1,y+44,110,y+33,129,y+42,87,y+49,1,y+66);
                CTRail(-8,y+41,115,-10,15,ink,edge);CTLine(-9,y+42,107,y+32,5,ink);
                CTLine(-9,y+40,107,y+30,1.3f,edge,138);
                if((variant+h)%2==0)for(int k=0;k<3;k++){
                    float u=12+k*19,r=y+26-u*.095f;
                    BGP(k==0?0xad7777:0xd7baad,233,u,r,u+15,r-2,u+14,r+14,u+2,r+18);
                    CTLine(u+3,r+2,u+11,r+1,1.4f,shadow,200);
                    CTLine(u+3,r+5,u+11,r+4,.9f,shadow,148);
                }
            }
            BGP(ink,220,137,y+6,154,y+12,154,y+33,137,y+28);
            CTLine(137,y+27,154,y+33,1.5f,lit,180);
            if((h+variant)%2==0){
                float v=y+32;
                BGP(shadow,255,132,v,155,v+6,156,v+21,132,v+16);
                BGP(CTMix(body,lit,.50f),220,129,v,153,v+7,153,v+17,128,v+12);
                BGE(135,v+7,4,4,ink,174);BGE(135,v+7,1.9f,1.9f,lit,113);
                for(int i=0;i<3;i++)BGL(141,v+6+i*2,150,v+8+i*2,.55f,ink,144);
                BGU(shadow,216,.95f,153,v+6,162,v+6,163,v+20,167,v+23);
            }
            for(int k=0;k<18;k++){
                float u=CTRand(0,172),v=CTRand(y-10,y+48);
                CTLine(u,v,u+CTRand(2,8),v+CTRand(-1,1),CTRand(.4f,1.9f),k%3==0?edge:ink,53);
            }
        }
        g.Restore(st);
    }
    void CTGear(float px,float py,float r,float angle,int dark,int bright,int alpha){
        var s=g.Save();g.TranslateTransform(px,py);g.RotateTransform(angle);g.ScaleTransform(r/100,r/100);
        for(int j=0;j<24;j++){
            BGP(dark,alpha,-8,-96,-6,-110,4,-110,8,-96);
            BGL(-5,-110,4,-110,1.8f,bright,alpha);
            if(j%4==0){
                BGP(dark,alpha,-13,-87,14,-87,8,-52,16,-17,-14,-17,-6,-55);
                BGL(-10,-84,-6,-52,1.6f,bright,alpha);
                BGE(0,-74,3,3,bright,alpha*2/3);
            }
            g.RotateTransform(15);
        }
        BGO(0,0,89,dark,alpha,19);BGO(0,0,81,bright,alpha,2);
        BGO(0,0,94,bright,alpha*2/3,1.4f);BGO(0,0,23,dark,alpha,17);BGO(0,0,29,bright,alpha,2);
        g.Restore(s);
    }
    void CTNeedle(float px,float py,float yscale,float lean,int stone,int edge,int tip){
        var st=g.Save();g.TranslateTransform(px,py);g.RotateTransform(lean);g.ScaleTransform(yscale,yscale);
        int wall=CTMix(stone,edge,.23f),dim=CTMix(stone,edge,.12f);
        BGP(stone,255,-46,0,43,0,56,682,-59,682);
        BGP(wall,255,9,0,43,2,54,682,13,682);
        BGP(dim,255,-38,0,-6,1,-10,682,-32,682);
        for(int i=0;i<4;i++){
            float y=i*90;BGR(-54,y-6,107,11,stone);CTLine(-55,y-6,53,y-6,1.8f,edge,167);
            for(int j=0;j<4;j++){
                float u=-39+21*j;
                BGQ(stone,234,u,y+75,u+1,y+3,u-1,y+24,u+8,y+11,u+20,y+25,u+15,y+22,u+16,y+75);
                CTLine(u+8,y+19,u+8,y+68,2,tip,143);
            }
            CTLine(41,y+5,44,y+78,1.8f,edge,148);
        }
        BGP(stone,255,-53,-8,-31,-34,-8,-108,7,-111,26,-44,56,-4);
        BGP(wall,255,-5,-101,4,-102,27,-45,54,-7,11,-9);
        CTLine(6,-111,27,-44,2,edge,217);CTLine(27,-44,54,-8,1.6f,edge,207);
        BGR(-13,-118,24,15,stone);CTLine(-4,-148,-1,-106,2.4f,stone);BGE(-4,-148,3,3,tip);
        for(int k=0;k<6;k++)CTLine(-19-k*3,-64+k*8,19+k*3,-65+k*8,1.8f,stone);
        BGE(-3,42,45,45,stone);BGO(-3,42,41,edge,210,1.6f);BGE(-3,42,35,35,tip,230);
        for(int j=0;j<12;j++){
            float z=j*.5236f;BGL(-3+30*BGSin(z),42+30*BGSin(z+1.57f),-3+35*BGSin(z),42+35*BGSin(z+1.57f),1.9f,stone);
        }
        BGO(-3,42,39,tip,153,.65f);BGO(-3,42,28,stone,132,.54f);
        for(int j=0;j<60;j++){
            float z=j*.10472f;BGL(-3+32*BGSin(z),42+32*BGSin(z+1.57f),-3+34*BGSin(z),42+34*BGSin(z+1.57f),.58f,stone,192);
        }
        for(int j=0;j<4;j++){
            float z=j*1.57f;
            BGE(-3+25*BGSin(z),42+25*BGSin(z+1.57f),1.3f,1.3f,stone,232);
        }
        for(int j=0;j<6;j++){
            CTLine(-18-j*4,-61+j*8,-14-j*4,-61+j*8,.93f,tip,118);
            CTLine(-31+j*5,-33+j*2,-28+j*5,-33+j*2,1.32f,tip,59);
        }
        for(int j=0;j<14;j++){
            float cy=CTRand(99,192),cx=CTRand(-37,41);
            CTLine(cx,cy,cx+5,cy,.74f,tip,73);
        }
        // Clock hands move above the cached skyline.


        BGE(-3,42,4,4,stone);BGE(-3,42,1.3f,1.3f,tip);
        g.Restore(st);
    }
    void CTMist(float y,int c,int a,int seed){
        var random=new Random(seed);
        for(int j=0;j<94;j++){
            float x=random.Next(-190,992),r=random.Next(25,91),q=y+random.Next(-28,49)+22*BGSin(x*.015f),w=r*2;
            BGQ(c,a,x-w,q,x-w*.46f,q+1,x-w*.41f,q-r*.31f,x-w*.14f,q-r*.36f,x-r*.18f,q-r*.62f,x+w*.34f,q-r*.58f,x+w*.33f,q-r*.16f,x+w*.43f,q-r*.01f,x+w*.79f,q-r*.05f,x+w,q,x+w*.83f,q+r*.1f,x-w*.68f,q+r*.12f,x-w,q);
        }
    }
    void CTCable(float x,float y,float w,float diff,int c,int seed){
        BGU(c,211,1.5f,x,y,x+w*.34f,y+50,x+w*.64f,y+58+diff,x+w,y+diff);
        BGU(c,214,.88f,x+2,y+5,x+w*.34f,y+48,x+w*.64f,y+61+diff,x+w,y+diff+5);
        BGU(c,210,1.1f,x+2,y+11,x+w*.34f,y+75,x+w*.64f,y+83+diff,x+w,y+diff+14);
        if(seed%2==0){
            BGL(x+w*.51f,y+42+diff*.52f,x+w*.51f,y+69+diff*.52f,1,c,210);
            BGE(x+w*.51f,y+45+diff*.52f,3,2,c,183);}
    }
    void NewCity(int key){
        var save=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
        CTR=new Random(354+key);CTSky(key);
        if(key==4){
            CTTown(key,0,321,.68f,0xc99495,0xffd8b0);
            CTHaze(228,560,0xffd8ab,207);
            CTTown(key,1,345,.87f,0xad7f8d,0xffca98);
            CTHaze(254,560,0xffcb9b,199);
            CTTown(key,2,382,1.17f,0x826783,0xffbb94);
            CTBlock(249,257,.74f,true,key);CTBlock(765,236,.77f,false,key);
            CTMist(394,0xffcea8,21,38);CTHaze(210,560,0xf9b493,103);
            CTBlock(126,202,.98f,true,key);CTBlock(903,271,1.13f,false,key);
            CTCable(13,107,303,108,0x483a59,1);CTCable(316,215,375,-15,0x5d4763,2);CTCable(691,200,334,-109,0x51405f,3);
            CTBlock(-43,149,1.17f,true,key);CTBlock(1032,129,1.23f,false,key);
            CTHaze(245,560,0x735577,110);CTHaze(365,560,0x30283e,221);
        }else if(key==5){
            CTTown(key,1,423,1.56f,0xb68c86,0xffd6a5);
            CTNeedle(470,307,.69f,8,0x99758a,0xffc08c,0xffde9f);
            CTNeedle(348,227,.5f,-6,0x866785,0xffcd9c,0xffedc7);
            CTHaze(193,560,0xffcfac,178);
            CTGear(909,192,162,-7,0x745571,0xe6a989,211);
            CTGear(782,326,95,8,0x654d69,0xde9380,231);
            CTMist(344,0xffdfbf,32,95);
            CTNeedle(180,164,1.38f,-6,0x43394e,0xe8a284,0xffd6a7);
            CTNeedle(867,238,1.18f,7,0x57415a,0xfbb18c,0xffddaa);
            CTGear(14,375,138,19,0x493549,0xe7a485,238);
            CTGear(119,454,71,8,0x403347,0xe7a485,225);
            CTMist(418,0xc8bcbb,41,66);CTHaze(266,560,0x91829c,192);
            CTMist(508,0xeab9a5,35,8);
        }else{
            CTMist(237,0xf48b7b,11,61);CTTown(key,0,376,.91f,0xba626e,0xffae86);
            CTNeedle(605,293,.48f,0,0x9e5463,0xff9e7b,0xffbc90);
            CTHaze(224,560,0xf68d77,156);
            CTTown(key,1,403,1.13f,0x6d435e,0xff9374);
            CTBlock(172,296,.59f,true,key);CTBlock(751,287,.81f,false,key);
            CTHaze(280,560,0xd76c74,127);
            CTNeedle(102,236,.91f,0,0x48284c,0xd9676a,0xffbf98);
            CTBlock(-42,294,1.09f,true,key);CTBlock(1061,233,1.28f,false,key);
            CTCable(-15,131,151,101,0x30213e,3);CTCable(826,213,215,-75,0x30213e,1);
            CTHaze(263,560,0x372243,198);
            for(int j=0;j<26;j++){
                float x=CTRand(-2,1001),y=CTRand(315,410);
                BGE(x,y,3,1.4f,0xffb591,175);BGE(x,y,9,6,0xff8b80,33);
            }
        }
        g.Restore(save);
    }
    void NewScroll(int key,float scroll){
        int ink=key==4?0x342c48:0x291e37,warm=0xffca8d;
        if(key==4){
            float d=(scroll*.245f+87)%874;
            for(int i=-1;i<=5;i++){
                float x=i*437+83-d,y=105+(i%2==0?28:0);
                if(x>1030||x< -455)continue;
                CTCable(x,y+14,437,i%2==0?-28:28,ink,i);
                if(x< -100)continue;
                BGL(x,y,x-5,561,8,ink,227);BGL(x+3,y,x-2,561,1.4f,0xe39a76,185);
                BGL(x-26,y+12,x+29,y+12,4,ink,227);
                for(int j=0;j<3;j++)BGL(x-18+j*19,y+5,x-18+j*19,y+14,3,ink,229);
                BGU(ink,240,4,x-1,y+96,x+20,y+95,x+17,y+68,x+58,y+73);
                BGE(x+60,y+75,15,6,ink);BGE(x+60,y+78,12,3,warm);
                for(int j=0;j<4;j++)BGE(x+60,y+80,8+5*j,5+5*j,warm,19);
                float sway=Sin(time*3.1f+i*3)*4+Sin(time*6.9f+i)*1.6f+LivingChase*6;
                var prop=g.Save();g.TranslateTransform(x,y+132);g.RotateTransform(sway);g.TranslateTransform(-x,-y-132);
                BGP(0xbe9996,226,x-9,y+133,x+8,y+131,x+7,y+160,x-11,y+157);
                for(int j=0;j<4;j++)BGL(x-5,y+138+j*4,x+4,y+137+j*4,1,ink,176);g.Restore(prop);
            }
        }else if(key==5){
            float dx=(scroll*.18f)%1330;
            for(int i=0;i<2;i++){
                float x=1115+i*1330-dx;
                if(x>1160||x< -164)continue;
                CTGear(x,202+31*BGSin(scroll*.002f),86,time*9,0x48394f,0xc59085,155);
            }
        }
        for(int i=0;i<21;i++){
            float x=(i*191+time*(9+i%5)-scroll*.08f+4000)%1040-20,y=140+i*51%239+12*BGSin(time*.46f+i*5.4f);
            float a=.5f+.5f*BGSin(time*.97f+i);
            BGE(x,y,.5f+a,1+a*.6f,warm,(int)(70+124*a));
        }
    }
}


