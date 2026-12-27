using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
partial class Love{
    // Each rigid plate of the ink-and-paper puppet is painted at load time.
    const int MBK=0x332437,MBS=0x645066,MBD=0x48364d,MBL=0xffeac7,MBT=0xc89486,MBR=0xad414b;
    sealed class MBPart {
        public Bitmap art,half;public Rectangle box;
        public void Paint(Graphics gr) {
            float scale;
            using(var tr=gr.Transform){var m=tr.Elements;scale=m[0]*m[0]+m[1]*m[1];}
            gr.DrawImage(scale<.57f?half:art,box);
        }
    }
    MBPart MBHead,MBChest,MBFeet,MBFist,MBBox,MBStrip,MBScarf;
    MBPart MBDraw(int x0,int y0,int w,int h,Action paint){
        var p=new MBPart{box=new Rectangle(x0,y0,w,h),art=new Bitmap(w*3/2,h*3/2,PixelFormat.Format32bppPArgb),half=new Bitmap(w*3/4,h*3/4,PixelFormat.Format32bppPArgb)};
        var original=g;
        using(var brush=Graphics.FromImage(p.art)){
            g=brush;g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(1.5f,1.5f);g.TranslateTransform(-x0,-y0);
            paint();
        }
        g=original;
        using(var brush=Graphics.FromImage(p.half)){
            brush.InterpolationMode=InterpolationMode.HighQualityBicubic;
            brush.DrawImage(p.art,0,0,p.half.Width,p.half.Height);
        }
        return p;
    }
    static PointF[] MBPath(params float[] data){
        var pts = new PointF[data.Length/2];
        for(int i=0;i<pts.Length;i++)pts[i]=new PointF(data[i*2],data[i*2+1]);return pts;
    }
    void MBInkWash(string path,int a,int b,float w=4.1f,float angle=65){
        var shape=Sketch(path);var rect=shape.GetBounds();rect.Inflate(1,1);
        using(var grad=new LinearGradientBrush(rect,BGC(a),BGC(b),angle))g.FillPath(grad,shape);
        Nib(path,MBK,w);
    }
    void MBLettering(string text,float x0,float y0,float size,int col,float angle){
        var st=g.Save();g.TranslateTransform(x0,y0);g.RotateTransform(angle);
        using(var f=new Font("KaiTi",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var br=new SolidBrush(BGC(col)))
        using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
            g.DrawString(text,f,br,0,0,fmt);
        g.Restore(st);
    }
    void MBPage(float x0,float y0,float scale,float turn,int front,int back){
        var st=g.Save();g.TranslateTransform(x0,y0);g.RotateTransform(turn);g.ScaleTransform(scale,scale);
        MBInkWash("-40 -58 c -11 -47 15 -60 41 -53 c 53 -2 17 13 41 57 l 28 54 l 23 60 c 1 53 -19 67 -42 55 c -59 14 -26 -4 -40 -58 z",front,back,3.8f);
        Wash("-39 -53 c -16 -48 21 -56 39 -50 c 40 -49 40 -47 42 -45 c 15 -50 -23 -39 -38 -49 z",0xffdeb1,-1,0,193);
        Nib("-23 -35 l 8 -36",0x935e68,4,202);
        for(int i=0;i<5;i++){float u=i%2==1?12:26;BGL(-26-i,-21+12*i,u,-23+12*i,2.8f,0x875f64,126);}
        BGO(14,25,13,MBR,177,2.1f);BGL(7,27,20,22,3,MBR,182);
        g.Restore(st);
    }
    void InitMonster(){
        MBHead=MBDraw(191,-12,239,246,delegate{
            // A gabled house with a moonlit roof, a crooked chimney and embers behind the shutters.
            MBInkWash("223 101 l 266 42 l 380 75 l 397 164 l 346 194 l 303 212 l 243 202 z",0xffd6a1,0x95758a,5);
            Wash("331 87 l 380 75 l 395 163 l 345 193 z",MBS,MBK,3.5f);
            Wash("222 103 l 263 42 l 340 94 l 336 128 l 326 113 l 267 72 l 231 124 z",0xb67d71,-1,0,160);
            Wash("325 68 l 325 24 l 353 22 l 356 70 z",0x9e6870,MBK,4);
            Wash("339 24 l 353 22 l 356 70 l 340 60 z",MBD,-1);
            Wash("319 19 l 349 13 l 358 17 l 358 28 l 321 32 z",0xb8857d,MBK,4);
            Nib("321 20 l 347 15 l 351 17",MBL,2.4f);
            MBInkWash("202 111 l 258 42 l 293 35 l 320 42 l 397 85 l 401 96 l 341 111 l 264 62 l 214 120 z",0xe07a69,0x722f4a,5);
            Wash("259 42 l 272 43 l 348 94 l 396 85 l 399 95 l 341 108 z",0x7d3349,-1);
            Nib("203 109 l 257 44 l 294 37 l 311 42",0xffc284,3.6f);
            Nib("266 48 l 343 96 l 379 90",0xf19371,2.6f);
            Nib("287 49 l 315 48 l 324 53",0x682c45,2.2f);
            Wash("254 88 l 280 83 l 286 104 l 258 110 z",0xffcd7c,MBD,3.6f);
            Nib("268 86 l 272 107",MBD,2.7f);Nib("257 99 l 281 94",MBD,2.6f);
            Wash("356 119 l 371 114 l 375 135 l 360 140 z",0xfcad6a,MBK,3.1f);
            Nib("367 118 l 369 137",MBK,2.6f);
            Wash("234 130 l 264 135 l 259 128 l 289 139 l 334 104 l 331 118 l 345 114 l 342 143 l 355 137 l 351 177 l 344 187 l 324 180 l 314 195 l 295 184 l 283 204 l 262 193 l 250 194 l 236 164 l 243 168 z",0x2c1f34,MBK,3.2f);
            Wash("246 143 l 284 151 c 270 175 259 164 246 143 z",0xffbe57,0xaa4435,2.8f);
            Wash("305 141 l 335 109 c 339 135 325 151 305 141 z",0xffbe57,0xaa4435,2.8f);
            Wash("260 181 l 266 171 l 281 180 l 291 162 l 303 175 l 317 157 l 326 167 l 338 157 l 331 176 l 320 171 l 311 183 l 293 178 l 284 190 l 268 181 z",0xb25851,-1);
            Nib("238 130 l 265 135 l 259 128 l 289 139",0x794856,2.8f);
            Nib("234 106 l 237 123 l 244 127",MBL,3.1f);
        });
        MBChest=MBDraw(66,97,468,476,delegate{
            MBInkWash("141 256 c 156 164 210 145 243 168 l 267 197 l 346 150 l 425 186 l 415 236 c 469 244 438 280 458 310 l 424 298 l 464 366 l 421 368 l 455 432 l 401 414 l 456 516 l 349 486 l 159 525 l 167 443 l 97 456 l 160 366 z",0x896477,MBK,5);
            MBPage(425,257,1.04f,-29,0xdaa58d,MBS);MBPage(429,346,1.14f,-20,0xdfb299,MBS);
            MBPage(173,330,1.23f,24,0xd3a192,MBS);MBPage(351,423,1.35f,20,0xcca799,MBS);
            MBPage(162,437,.99f,34,0xffc693,0x946273);
            MBInkWash("202 214 c 246 220 348 180 402 199 c 409 225 396 240 406 268 l 396 268 l 404 291 c 421 351 411 400 370 441 l 358 440 l 343 469 l 273 490 l 271 501 l 241 496 l 232 512 c 215 503 201 505 180 504 c 232 447 240 371 230 339 l 233 330 l 219 340 c 224 281 226 248 202 214 z",0xffe5bd,0xba8287,4.7f,77);
            Wash("210 218 c 247 223 332 190 394 204 l 389 216 c 334 211 265 234 218 227 z",MBL,-1);
            Wash("376 201 l 402 199 c 409 225 396 240 406 268 l 396 268 l 404 291 c 421 351 411 400 370 441 l 358 440 l 343 469 l 273 490 c 366 421 407 319 376 201 z",0x71445a,-1,0,96);
            Nib("238 236 c 294 230 333 212 373 217",0xba7465,3);
            Nib("246 318 c 298 310 333 299 379 302",MBR,4,199);
            MBLettering("房贷",308,269,66,0x492c3a,-7);
            for(int i=0;i<6;i++){float j=338+i*17;BGL(251-i*1.5f,j,i%2==0?350:317,j-11,4,0x87545b,116);}
            BGO(337,373,54,MBR,208,5);BGO(337,373,47,MBR,185,2.4f);MBLettering("还款",337,374,37,MBR,-18);
            Nib("189 499 l 223 491 l 233 497",MBL,2.3f);
            Nib("284 484 l 301 467 l 341 465",0x713e54,2.8f);
            Nib("220 232 l 227 252 l 229 276",MBL,3);
        });
        MBFeet=MBDraw(-3,354,572,302,delegate{
            MBInkWash("65 626 l 70 570 l 91 559 l 99 497 l 170 447 l 181 395 l 378 401 l 433 495 l 485 550 l 491 593 l 537 624 l 498 639 l 34 639 z",0x745167,MBK,5);
            Wash("171 479 l 222 505 l 195 567 l 265 548 l 297 621 l 363 548 l 426 571 l 460 627 l 106 632 l 126 544 z",0x31243b,-1);
            MBPage(135,511,.93f,32,MBT,MBS);MBPage(424,515,1.15f,-37,0xc89a88,MBS);
            MBPage(207,561,.91f,37,0xd6ad97,MBS);MBPage(351,525,1,17,0xb68b81,MBS);
            MBPage(88,588,.74f,-62,0xb7867d,MBS);MBPage(459,592,.7f,67,0xc49d8e,MBS);
            MBInkWash("24 632 l 67 604 l 144 615 l 191 590 l 241 608 l 313 588 l 360 612 l 415 608 l 480 623 l 526 599 l 518 624 l 551 638 l 34 641 z",0x8c666d,0x39283c);
            MBPage(307,610,.48f,71,0xce9781,MBS);MBPage(193,617,.48f,94,0xfdd5ad,0x916773);
        });
        MBFist=MBDraw(-3,143,215,204,delegate{
            MBInkWash("169 219 c 194 213 214 238 199 268 c 192 281 185 303 162 311 l 163 285 c 139 300 107 294 91 279 l 71 286 c 61 298 63 306 77 326 c 49 320 35 302 51 269 l 29 272 c 17 286 18 301 20 312 c 12 307 3 273 17 252 l 45 236 l 86 231 c 70 204 51 198 36 222 c 35 187 66 178 97 199 l 111 208 c 102 173 145 141 154 179 l 156 213 z",0x9e6972,0x39283e,4.4f);
            Wash("51 268 l 81 245 l 115 246 l 133 228 l 137 253 l 178 267 l 151 282 l 124 279 l 104 272 l 96 264 l 67 273 l 51 298 z",0x3b2339,-1,0,140);
            Wash("40 207 l 60 206 l 34 239 z",MBL,MBK,3);
            Wash("110 189 l 136 188 l 113 229 z",0xf8c082,MBK,3.5f);
            Wash("161 285 l 184 274 l 161 316 z",0xf9c187,MBK,3.6f);
            Wash("50 304 l 66 296 l 81 329 z",MBL,MBK,3.4f);
            Wash("9 275 l 26 278 l 20 313 z",MBL,MBK,3.5f);
            Nib("32 244 l 70 237 l 84 232",0xe6a48a,3);
            Nib("139 253 l 155 248 l 177 263",MBD,4);
            Nib("113 183 c 122 169 141 161 146 181",0xffc393,3);
        });
        MBBox=MBDraw(103,310,147,162,delegate{
            var st=g.Save();g.TranslateTransform(188,386);g.RotateTransform(23);
            MBInkWash("-41 -49 l 29 -51 l 41 -38 l 41 63 l -29 66 l -42 54 z",MBS,MBK);
            Wash("-40 -48 l 29 -50 l 29 54 l -41 56 z",0x866272,MBK,3.6f);
            Wash("-31 -38 l 20 -39 l 20 -17 l -31 -16 z",0xf4ba88,MBK,3.4f);
            MBLettering("30 Y", -5,-27,15,MBK,0);
            for(int j=0;j<12;j++){float x=-30+(j%3)*18,y=-7+(j/3)*14;BGR(x,y,13,10,j==11?MBR:0xd4ad9d);}
            g.Restore(st);
        });
        MBStrip=MBDraw(104,121,178,172,delegate{MBPage(200,210,.95f,-41,MBL,MBT);});
        MBScarf=MBDraw(323,66,198,225,delegate{MBPage(407,176,1.17f,-17,MBL,0xaf7580);});
    }
    static float MBSin(float angle){return(float)Math.Sin(angle);}
    static float MBCos(float angle){return(float)Math.Cos(angle);}
    static float MBRange(float v){return Math.Max(0,Math.Min(1,v));}
    static float MBSmooth(float v){v=MBRange(v);return v*v*(3-2*v);}
    static float MBWave(float t0,float l,float a,float b,float r){return MBSmooth((t0-l)/(a-l))*(1-MBSmooth((t0-b)/(r-b)));}
    Color MBInk=Color.FromArgb(59,39,49),MBShade=Color.FromArgb(94,64,73),MBPaper=Color.FromArgb(225,197,184);
    void MBPoly(Color fill,Color stroke,float thick,params float[] xy){
        var pts=MBPath(xy);
        using(var br=new SolidBrush(fill))g.FillPolygon(br,pts);
        if(thick>0)using(var p=new Pen(stroke,thick)){p.LineJoin=LineJoin.Round;g.DrawPolygon(p,pts);}
    }
    readonly System.Collections.Generic.Dictionary<int,Bitmap> MBGlows=new System.Collections.Generic.Dictionary<int,Bitmap>();
    void MBGlow(float x0,float y0,float r,int alpha,Color color){
        if(r<1||alpha<=6)return;
        int opacity=Math.Min(255,((alpha+7)/16)*16);
        var tint=Color.FromArgb(opacity,color);
        Bitmap image;
        if(!MBGlows.TryGetValue(tint.ToArgb(),out image)){
            image=new Bitmap(96,96,PixelFormat.Format32bppPArgb);
            using(var gr=Graphics.FromImage(image))
            using(var path=new GraphicsPath()){
                path.AddEllipse(0,0,96,96);
                using(var glow=new PathGradientBrush(path)){
                    glow.CenterColor=tint;glow.SurroundColors=new Color[]{Color.FromArgb(0,color)};gr.FillPath(glow,path);
                }
            }
            MBGlows.Add(tint.ToArgb(),image);
        }
        g.DrawImage(image,x0-r,y0-r,2*r,2*r);
    }
    void MBSlip(float px,float py,float angle,float size,float alpha){
        if(alpha<=.035f)return;
        var st=g.Save();g.TranslateTransform(px,py);g.RotateTransform(angle);g.ScaleTransform(size,size);
        int opacity=(int)(255*MBRange(alpha));
        MBPoly(Color.FromArgb(opacity,MBPaper),Color.FromArgb(opacity,MBInk),2,-24,-38,-10,-35,25,-36,23,-14,30,29,10,36,-20,36,-25,-7);
        using(var p=new Pen(Color.FromArgb(opacity*2/3,133,80,83),3)){
            g.DrawLine(p,-13,-24,9,-23);g.DrawLine(p,-16,-12,15,-11);g.DrawLine(p,-14,-3,14,-3);g.DrawLine(p,-14,6,14,5);g.DrawEllipse(p,0,9,18,14);}
        g.Restore(st);
    }
    void MBBone(float ax,float ay,float bx,float by,float width,bool cuff){
        var st=g.Save();g.TranslateTransform(ax,ay);
        float len=(float)Math.Sqrt((bx-ax)*(bx-ax)+(by-ay)*(by-ay));
        float w=width;
        g.RotateTransform((float)(180/Math.PI*Math.Atan2(by-ay,bx-ax)));
        MBPoly(MBShade,MBInk,4,-.55f*w,-.83f*w,.27f*len,-w,len,-.79f*w,len+.45f*w,.21f*w,len-.06f*w,.82f*w,.67f*len,w,-.5f*w,.79f*w,-.96f*w,.17f*w);
        MBPoly(Color.FromArgb(125,48,27,43),MBInk,0,-.36f*w,.15f*w,.45f*len,.44f*w,len,.03f*w,len-.06f*w,.80f*w,.67f*len,.95f*w,-.49f*w,.76f*w);
        MBPoly(Color.FromArgb(163,125,123),MBInk,0,-.4f*w,-.59f*w,.35f*len,-.86f*w,.67f*len,-.66f*w,.15f*len,-.57f*w);
        if(cuff){
            MBPoly(Color.FromArgb(175,143,141),MBInk,3,.26f*len,-1.16f*w,.77f*len,-.85f*w,len-.26f*w,1.01f*w,.22f*len,1.22f*w,.38f*len,.17f*w);
            MBPoly(Color.FromArgb(197,169,159),MBInk,2,.14f*len,-.97f*w,.69f*len,-1.11f*w,.68f*len,-.51f*w,.21f*len,.15f*w);
        }
        g.Restore(st);
    }
    void MBArm(float sx,float sy,float wx,float wy,int sign,float raise,float swing,float power,float motion){
        // Solve elbow using a bent two-segment chain in shoulder space.
        float dx=wx-sx,dy=wy-sy;dx=sign*Math.Max(30,dx*sign);
        float b=(float)Math.Sqrt(Math.Max(1,dx*dx+dy*dy));
        float bend=Math.Min(57,(float)Math.Sqrt(Math.Max(100,115*115-.25f*b*b)));
        float ex=(wx+sx)*.5f-sign*dy*bend/b,ey=(wy+sy)*.5f+sign*dx*bend/b;
        MBBone(sx,sy,ex,ey,44,false);
        MBBone(ex,ey,wx,wy,39,true);
        var cache=g.Save();g.TranslateTransform(wx,wy);g.ScaleTransform(-sign,1);
        g.RotateTransform(7*MBSin(motion)+raise*58-swing*33-6);
        g.TranslateTransform(-157,-240);
        MBFist.Paint(g);
        if(power>.01f){
            MBGlow(95,234,80,(int)(96*power),Color.OrangeRed);
            MBGlow(94,225,36,(int)(148*power),Color.Orange);
        }
        g.Restore(cache);
    }
    void MBEyes(float flare,float tired){
        float pulse=MBSin(time*5.7f);
        int opacity=(int)((1-tired*.75f)*(110+flare*110+19*pulse));
        MBGlow(270,152,33+flare*30,opacity,Color.DarkOrange);
        MBGlow(324,129,42+flare*32,opacity,Color.DarkOrange);
        Color light=Color.FromArgb((int)((1-tired)*(153+flare*93)),255,239,150);
        MBPoly(light,MBInk,0,259,147,281,153,274,161,266,159);
        MBPoly(light,MBInk,0,311,141,332,111,333,129,329,137,323,140);
        float close=Math.Max(tired*.85f,MBWave(time%5.4f,4.87f,4.94f,4.95f,5.07f))*(1-flare);
        if(close>.01f){
            var lid=Color.FromArgb(76,48,54);
            MBPoly(lid,MBInk,0,251,141,285,151,285-7*close,151+15*close,251+10*close,141+22*close);
            MBPoly(lid,MBInk,0,307,142,336,101,336,101+42*close,307+9*close,142+2*close);}
    }
    // Each shatter propagates from a hit on the red stamp into the
    // architecture, followed by a visibly different silhouette.
    void MBDetach(MBPart part,float progress,float dx,float dy,float turn){
        if(progress>=.9999f)return;
        if(progress>.0001f){
            float u=progress,k=1-Smooth((u-.46f)/.54f);
            if(k<.002f)return;
            float px=part.box.X+part.box.Width*.5f,py=part.box.Y+part.box.Height*.5f;
            g.TranslateTransform(px+dx*u,py+dy*u-39*Sin(u*3.14159f));
            g.RotateTransform(turn*u);g.ScaleTransform(k,k);g.TranslateTransform(-px,-py);
        }
        part.Paint(g);
    }
    void MBSplit(string path,float blend,float edge=6.2f){
        if(blend<.01f)return;
        int opacity=(int)(255*blend);
        Nib(path,0x42243e,edge,opacity);
        Nib(path,0xff8951,edge*.4f,opacity);
        Nib(path,0xffebb2,edge*.15f,(int)(opacity*(.78f+.19f*Sin(time*6))));
    }
    void MBFurnace(float rage,float ruins){
        float power=rage*(1-ruins*.72f);
        if(power<.01f)return;
        MBGlow(298,267,346,(int)(167*power),Color.Crimson);
        for(int j=0;j<14;j++){
            float u=(time*(.3f+j%3*.08f)+j*.916f)%1;
            float p0=282+(j%2==0?-1:1)*(166+48*Sin(u*6.28f+j*3.1f));
            float wave=Sin(u*3.14159f)*power;
            var flame=g.Save();g.TranslateTransform(p0,581-u*478);g.RotateTransform(21*Sin(time*3.3f+j*3));
            g.ScaleTransform(.7f+.3f*wave,.6f+.5f*wave);
            Wash("0 37 c -30 19 -20 -3 -5 -24 l -3 -12 c 12 -32 -6 -55 8 -82 c -3 -41 32 -37 24 5 c 20 24 10 33 0 37 z",0xe14d3d,-1,0,(int)(183*wave));
            Wash("-4 24 c -15 6 9 -2 8 -24 c 23 6 13 24 -4 24 z",0xffcd73,-1,0,(int)(242*wave));
            g.Restore(flame);
        }
    }
    void MBFaceWear(float crack,float rage,float ruins){
        MBSplit("296 39 l 303 55 l 293 62 l 312 79 l 308 92 l 321 108",crack,6.8f);
        MBSplit("293 62 l 284 59 l 277 65",crack,3.3f);
        MBSplit("375 73 l 363 94 l 376 102 l 363 115 l 362 133",rage);
        if(rage>.005f){
            float glow=rage*(1-.48f*ruins);
            int alpha=(int)(230*glow);
            Wash("247 143 l 280 150 l 235 108 l 245 125 l 205 101 c 228 142 248 154 247 143 z",0xe83e38,-1,0,alpha);
            Wash("323 118 c 339 87 356 115 372 54 c 377 80 361 119 328 129 z",0xe53533,-1,0,alpha);
            Nib("214 110 c 229 122 241 141 262 146",0xffbd58,3.4f,alpha);
            Nib("330 119 c 348 102 359 113 371 67",0xffb852,4,alpha);
            MBGlow(282,139,89,(int)(159*glow),Color.Red);
        }
        if(ruins>.01f){
            int k=(int)(255*ruins);
            Wash("214 98 l 239 74 l 235 99 l 250 94 l 246 121 l 229 110 l 219 114 z",MBD,MBK,2.8f,k);
            Wash("328 44 l 347 46 l 351 38 l 359 40 l 361 58 l 343 55 z",0x523149,MBK,2,k);
            MBSplit("228 87 l 228 104 l 247 111 l 240 127",ruins);
            MBSplit("379 85 l 341 104 l 347 128",ruins,5.1f);
        }
    }
    void MBTorsoWear(float crack,float rage,float ruins){
        MBSplit("403 289 l 363 321 l 371 331 l 343 354 l 344 367 l 312 386 l 316 403 l 288 426 l 296 431 l 269 492",crack,8);
        MBSplit("372 331 l 381 329 l 395 356",crack,4);
        MBSplit("312 386 l 286 377 l 275 386 l 254 384",crack,4.6f);
        MBSplit("232 329 l 269 323 l 288 334 l 304 327 l 325 345 l 343 354",rage,7);
        MBSplit("313 174 l 321 194 l 310 215 l 321 222 l 304 247 l 322 260 l 313 286 l 327 291 l 322 312 l 344 337",rage,5.7f);
        if(rage>.02f){
            int glow=(int)(201*rage*(1-.85f*ruins));
            BGO(337,373,64+3*Sin(time*6),0xff5537,glow,4.5f);
            MBGlow(334,368,113,glow,Color.OrangeRed);
        }
        if(ruins>.01f){
            int k=(int)(255*ruins);
            Wash("224 368 l 273 395 l 247 414 l 258 434 l 226 422 l 197 479 l 224 405 z",MBD,MBK,3,k);
            Wash("413 271 l 385 295 l 396 323 l 380 341 l 411 332 l 426 375 l 449 352 l 434 299 z",0x5c3c54,MBK,3,k);
            Wash("278 484 l 295 458 l 317 461 l 341 426 l 361 441 l 346 493 l 294 506 z",MBD,MBK,3,k);
            Nib("225 370 l 269 395 l 248 412",MBL,3.6f,k);
            Nib("407 278 l 391 295 l 400 318",MBL,3.4f,k);
            MBSplit("278 209 l 261 233 l 248 221 l 238 249 l 218 254",ruins,7.3f);
            MBSplit("386 361 l 395 381 l 426 395 l 414 412 l 444 456",ruins,7.6f);
            MBGlow(340,370,82,(int)(135*ruins),Color.HotPink);
            HeartSymbol(340,369,25+2*Sin(time*4.6f),BGC(0xf66a7c,k),BGC(MBL,k));
        }
    }
    void MBShardBurst(float z,int stage){
        if(stage<1||z<=.018f||z>.994f)return;
        float q=MBRange((z-.018f)/.976f);
        float a=MBWave(q,0,.12f,.58f,1);
        MBGlow(326,348,232,(int)(170*a),Color.Gold);
        for(int j=0;j<14;j++){
            float angle=j*2.39996f+stage*.874f;
            float radial=(1-(1-q)*(1-q))*(230+((j*37)%183));
            float p0=298+radial*MBSin(angle),p1=342-radial*MBCos(angle)-206*q+248*q*q;
            if(j%3==1)MBSlip(p0,p1,j*34+q*389,.31f+j*.024f,a);
            else{
                var st=g.Save();g.TranslateTransform(p0,p1);g.RotateTransform(j*35+q*423);
                Wash("-14 -17 l 8 -11 l 12 12 l 4 6 l -5 18 l -4 1 z",j%2==0?0xbc605b:0xfbd8a2,MBK,2,(int)(255*a));
                Nib("-9 -13 l 6 -8",MBL,2,(int)(255*a));g.Restore(st);
            }
        }
    }
    void Monster(float p,float bottom,float height,int action,float phase){
        if(height<4)return;
        float z=MBRange(phase),at=action==1?.29f:action==4?.45f:.32f;
        int stage=scene==8?hearts:0;
        float morph=action==8?MBSmooth((z-.07f)/.37f):1;
        float crack=stage==1?morph:stage>1?1:0;
        float rage=stage==2?morph:stage>2?1:0;
        float ruins=stage==3?morph:stage>3?1:0;
        float end=stage>=4?MBSmooth((goodbye-.035f)/.7f):0;
        float fury=rage*(1-ruins*.77f)*(1-end);
        height*=1+.052f*fury-.072f*ruins-.13f*end;
        float recoil=action==8?MBWave(z,0,.13f,.21f,.85f):0;
        bool attack=action>=1&&action<=4;
        float wind=attack?MBWave(z,0,at-.11f,at-.072f,at+.028f):0;
        float strike=attack?MBWave(z,at-.076f,at+.014f,at+.088f,at+.353f):0;
        float magic=action==2||action==3?MBWave(z,.05f,.32f,.51f,.83f):0;
        if(action==9){wind=MBWave(z,0,.105f,.136f,.24f);magic=MBWave(z,.1f,.23f,.75f,.93f);}
        float hit=attack?MBWave(z,at-.005f,at+.04f,at+.048f,at+.145f):0;
        float tired=action==6?1:.29f*ruins+.71f*end,run=action==5?1:0,spawn=action==7?MBWave(z,0,.34f,.55f,1):0;
        float heavy=action==4?1:0,rake=action==1?1:0;
        float slam=strike*(rake+heavy);
        float pulse=MBSin(time*2.65f),sway=MBSin(time*1.84f),pace=MBSin(time*9);
        float lift=wind*(heavy*.32f+.68f)+.84f*magic+spawn*.43f;
        float power=MBRange(wind*.93f+strike*.78f+magic*.91f+spawn);
        float up=MBRange(lift*1.13f);float fold=action==3?magic:0;
        float xx=fury*3*MBSin(time*35)+21*recoil+6*sway+18*wind-27*slam-10*magic+run*pace*9;
        float yy=ruins*11+fury*5*MBSin(time*8)-13*recoil+7*pulse-13*wind-16*magic+23*slam+9*hit+12*run*Math.Abs(pace)+24*tired;
        float angle=12*recoil+1.8f*sway+5*wind-8*slam-4*magic-3*run-5*tired;
        float leftx=164+xx-10*sway-53*up-28*strike-32*fold+73*up*rake-31*pace*run;
        float lefty=243+yy+12*MBSin(time*2.65f-.8f)-156*up+218*slam+132*fold+40*up*rake+57*tired+26*pace*run;
        float rightx=432+xx+8*sway+18*up-12*slam+run*(61+pace*52);
        float righty=280+yy+14*MBSin(time*2.65f+.9f)-176*up+116*slam+137*rake*up-70*rake*slam+57*tired-20*run-49*pace*run;
        var sceneState=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.TranslateTransform(p,bottom);g.ScaleTransform(height/630f,height/630f);g.TranslateTransform(-276,-641);
        using(var blob=new SolidBrush(Color.FromArgb(78,30,16,35)))g.FillEllipse(blob,0,619,549,39);

        for(int j=0;j<5;j++){
            float drift=time*(.23f+.04f*(j%3))+j*.2f;
            float u=drift-(float)Math.Floor(drift);
            float px=(j%2==0?36:499)+27*MBSin(drift*8+j*3);
            MBSlip(px,566-u*524,(j%2==0?-1:1)*(37+u*210),.42f+.3f*power,MBWave(u,0,.26f,.77f,1)*(.67f+.31f*power)*(1-tired));
        }
        MBFurnace(rage*(1-end),ruins);MBFeet.Paint(g);
        for(int j=0;j<3;j++){
            float swing=time*2.5f+j*77;
            MBSlip(93+168*j+13*MBSin(swing),525+27*MBCos(swing*.24f)+run*pace*9,42+j*45+MBSin(swing)*9,.95f,.82f*power);
        }
        MBArm(386+xx,258+yy,rightx,righty,1,up*(1-rake),slam,power,time*2.65f);
        var torso=g.Save();g.TranslateTransform(273+xx,463+yy);g.RotateTransform(angle);g.TranslateTransform(-273,-463);
        MBPoly(MBShade,MBInk,3,222,197,291,161,360,141,380,228,261,273);
        MBChest.Paint(g);MBTorsoWear(crack,rage,ruins);
        var calc=g.Save();g.TranslateTransform(218,335);g.RotateTransform(7*MBSin(time*2.66f-1.29f)+15*strike-8*wind+7*run*pace);g.TranslateTransform(-218,-335);
        MBDetach(MBBox,ruins,-99,170,122);g.Restore(calc);
        var heads=g.Save();g.TranslateTransform(311,185+6*MBSin(time*2.65f-.69f)+10*slam+18*tired-5*wind);
        g.RotateTransform(-2.3f*MBSin(time*2.25f)-7*strike+5*wind-11*tired+run*4*pace);
        g.TranslateTransform(-311,-185);
        MBHead.Paint(g);MBFaceWear(crack,rage,ruins);MBEyes(MBRange(power+fury*.7f),Math.Max(tired,recoil));
        g.Restore(heads);
        var scarf=g.Save();g.TranslateTransform(379,160);g.RotateTransform(4*MBSin(time*3.4f)+9*wind-6*strike);g.TranslateTransform(-379,-160);
        MBDetach(MBScarf,ruins,112,-92,87);g.Restore(scarf);
        g.Restore(torso);
        MBArm(216+xx,245+yy,leftx,lefty,-1,up-fold*.7f,slam,power,time*2.65f+1);
        var strip=g.Save();g.TranslateTransform(226+xx,221+yy);g.RotateTransform(-6+29*up-29*slam+5*MBSin(time*3));g.TranslateTransform(-226,-221);MBDetach(MBStrip,crack,-126,-149,-101);g.Restore(strip);
        if(attack&&z>at-.02f&&z<at+.235f){
            float q=MBRange((z-at+.02f)/.255f);
            for(int j=0;j<7;j++){
                float ox=(j%2==0||slam>.1f?leftx:rightx),oy=j%2==0||slam>.1f?lefty:righty;
                MBSlip(ox+(ox>270?1:-1)*(65+q*(66+j*17)),oy+q*((j-3)*72-46),-32+j*48+q*346,.31f+j*.054f,MBWave(q,0,.15f,.46f,1));
            }
        }
        if(hit>.001f&&slam>.01f){
            MBGlow(leftx-76,lefty+90,134,(int)(136*hit),Color.OrangeRed);
            using(var pen=new Pen(Color.FromArgb((int)(180*hit),255,226,173),6)){
                g.DrawArc(pen,leftx-280,lefty-394,440,526,130,73);
                g.DrawArc(pen,leftx-235,lefty-386,370,505,104,84);
            }
        }
        if(action==8){
            MBShardBurst(z,stage);
            MBGlow(335,343,188,(int)(216*recoil),Color.HotPink);
            for(int i=0;i<7;i++){
                float u=MBRange(z*1.4f-i*.061f),v=MBWave(u,0,.14f,.67f,1);
                if(v<.02f)continue;
                var heartState=g.Save();g.TranslateTransform(286+MBSin(i*31.7f)*u*252,348-u*(i%3*82+198));
                g.RotateTransform(22*MBSin(i+time*6));g.ScaleTransform(v,v);
                Wash("0 25 c -11 16 -35 0 -27 -16 c -21 -28 -8 -27 0 -15 c 10 -28 23 -27 27 -17 c 32 -3 13 15 0 25 z",0xe9506a,0xffd6ad,3.1f);
                Nib("-19 -14 c -16 -20 -12 -19 -9 -16",0xffedd3,3.8f);
                g.Restore(heartState);
            }
        }
        g.Restore(sceneState);
    }
}


