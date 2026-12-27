using System;
using System.Threading;
using System.Runtime.InteropServices;
partial class Love {
#if TEST
    void InitMusic(){}
    void StopMusic(){}
    void MusicTick(){}
#else
    Thread bgmWorker;
    volatile int bgmTarget;
    volatile bool bgmStop;
    void MusicTick(){bgmTarget=musicOff||paused||Defeated?-1:ScoreScene;}
    void InitMusic(){
        if(bgmWorker!=null)return;
        MusicTick();bgmStop=false;
        bgmWorker=new Thread(BgmStream);bgmWorker.IsBackground=true;bgmWorker.Name="Our First Home - score";bgmWorker.Start();}
    void StopMusic(){
        bgmStop=true;
        if(bgmWorker!=null&&bgmWorker.Join(500))bgmWorker=null;}
    void BgmStream(){
        try{
            using(var device=new SongOutput()){
                if(!device.Open())return;
                var composer=new HomeSong();
                short[] data=new short[SongOutput.Block*2];
                while(!bgmStop){
                    if(!device.Available()){Thread.Sleep(5);continue;}
                    composer.Render(data,bgmTarget);
                    if(!device.Queue(data))return;
                }
            }
        }catch(Exception){/* A disconnected audio endpoint must not end the game. */}
    }
    // WinMM buffers are owned by this worker thread only. Four 32 ms blocks.
    sealed class SongOutput:IDisposable {
        public const int Rate=24000,Block=768;
        [StructLayout(LayoutKind.Sequential,Pack=2)]
        struct Wf{public ushort tag,ch;public uint hz,bps;public ushort align,depth,extra;}
        [StructLayout(LayoutKind.Sequential)]
        struct Wh{public IntPtr data;public uint size,done;public UIntPtr user;public uint flags,loops;public IntPtr next;public UIntPtr reserved;}
        [DllImport("winmm.dll")]static extern uint waveOutOpen(out IntPtr h,uint id,ref Wf format,IntPtr cb,IntPtr iv,uint options);
        [DllImport("winmm.dll")]static extern uint waveOutPrepareHeader(IntPtr h,IntPtr p,uint size);
        [DllImport("winmm.dll")]static extern uint waveOutWrite(IntPtr h,IntPtr p,uint size);
        [DllImport("winmm.dll")]static extern uint waveOutReset(IntPtr h);
        [DllImport("winmm.dll")]static extern uint waveOutUnprepareHeader(IntPtr h,IntPtr p,uint size);
        [DllImport("winmm.dll")]static extern uint waveOutClose(IntPtr h);
        static readonly int flagOffset=(int)Marshal.OffsetOf(typeof(Wh),"flags");
        static readonly uint headerSize=(uint)Marshal.SizeOf(typeof(Wh));
        IntPtr device;int cursor;
        readonly IntPtr[] data=new IntPtr[4],buffer=new IntPtr[4];
        readonly bool[] prepared=new bool[4];
        public bool Open(){
            Wf f=new Wf{tag=1,ch=2,hz=Rate,bps=Rate*4,align=4,depth=16};
            IntPtr handle;
            if(waveOutOpen(out handle,0xffffffff,ref f,IntPtr.Zero,IntPtr.Zero,0)!=0)return false;
            device=handle;
            for(int i=0;i<4;i++){
                data[i]=Marshal.AllocHGlobal(Block*4);buffer[i]=Marshal.AllocHGlobal((int)headerSize);
                Wh h=new Wh{data=data[i],size=Block*4};Marshal.StructureToPtr(h,buffer[i],false);
                if(waveOutPrepareHeader(device,buffer[i],headerSize)!=0)return false;
                prepared[i]=true;}
            return true;}
        public bool Available(){return (Marshal.ReadInt32(buffer[cursor],flagOffset)&16)==0;}
        public bool Queue(short[] samples){
            Marshal.Copy(samples,0,data[cursor],samples.Length);
            if(waveOutWrite(device,buffer[cursor],headerSize)!=0)return false;
            cursor=(cursor+1)%4;return true;}
        public void Dispose(){
            if(device==IntPtr.Zero)return;
            waveOutReset(device);
            for(int i=0;i<4;i++){
                if(prepared[i]&&waveOutUnprepareHeader(device,buffer[i],headerSize)!=0)continue;
                if(data[i]!=IntPtr.Zero)Marshal.FreeHGlobal(data[i]);
                if(buffer[i]!=IntPtr.Zero)Marshal.FreeHGlobal(buffer[i]);}
            waveOutClose(device);device=IntPtr.Zero;}
    }
#endif
    // Fully original adaptive score. One 16-bar cycle per cue with two
    // interwoven lines, independent instrumental colours, and a quiet return.
    sealed class HomeSong {
        const int Hz=24000,N=4096;
        const int Felt=0,Strings=1,Glass=2,Bass=3,Pluck=4,Reed=5,Drum=6,Tap=7,Hat=8,Tom=9,Bow=10,Piano=11;
        readonly float[][] bank=new float[12][];
        readonly float[] echoA=new float[7561],echoB=new float[9307];
        int posA,posB;
        readonly Random rng=new Random(6432);
        sealed class Note{
            public float[] wave;public float phase,detune,step,amp,decay,left,right;
            public int age,sustain,life,attack,wait;public bool hit;}
        readonly Note[] notes=new Note[40];
        int limit,current=-1,length,beat,until;
        float volume;
        static readonly int[] bpm={74,89,64,69,109,126,68,134,153,144,58,64,69,55};
        // Open voicings, bass root followed by four members in ascending order.
        static readonly int[,] chords={
            {38,54,57,61,64},{35,54,57,62,66},{31,55,59,62,69},{33,52,57,61,66},
            {40,55,59,62,66},{30,54,57,61,64},{33,52,57,62,67},{37,52,57,61,64},
            {35,54,59,62,66},{30,54,58,61,64},{36,52,55,59,62},{31,54,59,62,66},
            {38,54,57,62,66},{28,52,55,59,62},{33,55,57,61,64},{35,54,58,62,66}
        };
        static readonly int[,] changes={
            {0,7,1,11,4,5,2,6,0,7,1,3,11,4,6,3},
            {2,0,4,3,5,1,4,6,11,7,1,0,4,3,12,12},
            {1,1,11,11,13,13,9,9,8,5,11,2,10,13,15,9},
            {8,15,8,9,11,13,10,9,8,15,2,5,10,4,15,9},
            {1,2,0,3,1,11,4,3,11,3,5,1,2,6,0,9},
            {8,5,2,6,4,1,10,9,8,11,7,4,1,2,13,9},
            {11,0,4,1,2,5,4,6,0,3,1,5,11,4,6,3},
            {8,8,10,9,8,13,2,9,1,5,13,8,10,10,15,9},
            {4,1,2,6,8,2,13,9,1,2,0,3,4,5,11,14},
            {0,3,1,11,4,5,2,6,1,2,0,3,11,4,6,3},
            {8,5,11,6,0,3,4,6,0,11,1,4,2,6,12,12},
            {0,5,11,3,4,1,2,6,0,3,1,5,4,3,12,12},
            {12,11,4,6,1,5,2,3,12,3,11,6,4,3,12,12}
        };
        static readonly int[,] fingers={
            {1,2,3,2,4,3,2,3},{1,3,2,4,2,3,1,2},{1,2,3,1,4,2,3,2},{2,3,1,2,3,4,3,1}
        };
        static readonly int[,] upper={
            {3,0,4,2,0,1,2,0},{1,0,2,3,0,0,4,0},{2,0,0,1,3,0,4,3},{2,0,1,0,0,0,0,0},
            {4,3,0,1,2,0,0,3},{2,0,4,0,3,2,0,1},{3,2,0,4,0,0,2,0},{1,0,0,0,0,2,3,0}
        };
        public HomeSong(){
            for(int i=0;i<notes.Length;i++)notes[i]=new Note();
            for(int i=0;i<bank.Length;i++)bank[i]=new float[i>=Drum&&i<=Tom?Hz/2:N];
            for(int i=0;i<N;i++){
                double p=i*Math.PI*2/N,a=Math.Sin(p),b=Math.Sin(2*p),c=Math.Sin(3*p),d=Math.Sin(4*p);
                bank[Felt][i]=(float)(.78*a+.22*b+.12*c+.032*d);
                bank[Strings][i]=(float)(.76*a+.2*b+.13*c+.15*d+.045*Math.Sin(6*p));
                bank[Glass][i]=(float)(.81*a+.07*b+.12*d+.02*Math.Sin(7*p));
                bank[Bass][i]=(float)(.79*a+.29*b+.07*c);
                bank[Pluck][i]=(float)(.7*a+.18*c+.09*b+.08*Math.Sin(5*p));
                bank[Bow][i]=(float)(.53*a+.27*b+.16*c+.11*d+.088*Math.Sin(5*p)+.071*Math.Sin(6*p)+.042*Math.Sin(8*p));
                bank[Piano][i]=(float)(.84*a+.204*b+.071*c+.033*d+.013*Math.Sin(6*p));
                bank[Reed][i]=(float)(.8*a+.19*c+.09*d-.05*b);}
            double last=0;
            for(int i=0;i<Hz/2;i++){
                double t=(double)i/Hz,q=rng.NextDouble()*2-1,edge=(q-last)*.53;last=q;
                double fade=Math.Min(1,t*910);
                bank[Drum][i]=(float)(Math.Sin(329*t+12*(1-Math.Exp(-63*t)))*Math.Exp(-14*t)*fade);
                bank[Tap][i]=(float)((.63*q+.4*Math.Sin(t*1240))*Math.Exp(-23*t)*fade);
                bank[Tom][i]=(float)((.81*Math.Sin(526*t+4.6*(1-Math.Exp(-87*t)))+.29*Math.Sin(791*t)+.23*q*Math.Exp(-20*t))*Math.Exp(-11*t)*fade);
                bank[Hat][i]=(float)(edge*Math.Exp(-53*t)*fade);
            }}
        static readonly float[] falls={1.6f,.1f,2.25f,.84f,5.3f,.36f,0,0,0,0,2.9f,1.18f};
        static readonly float[] fades={.006f,.38f,.003f,.012f,.003f,.062f,0,0,0,0,.013f,.007f};
        void Play(int instrument,int pitch,float level,float count,float side,int lag=0){
            if(limit==notes.Length)return;
            var n=notes[limit++];n.wave=bank[instrument];n.hit=instrument>=Drum&&instrument<=Tom;
            n.wait=lag;n.phase=n.detune=0;n.amp=level;
            n.step=n.hit?1:(float)(N*440.0/Hz*Math.Pow(2,(pitch-69)/12.0));
            n.decay=(float)Math.Exp(-falls[instrument]/Hz);
            n.age=0;n.attack=1+(int)(fades[instrument]*Hz);
            n.sustain=n.hit?Hz/3:(int)(length*count);
            n.life=n.sustain+(n.hit?260:instrument==Bow?1390:instrument==Piano?10722:instrument==Strings?11300:instrument==Reed?4450:3120);
            n.left=1-side*.45f;n.right=1+side*.45f;}
        // "Due by midnight" and "Hold on". Low strings play an uneven 3+3+2
        // pulse in the solo battle, then answer each other in sixteenths.
        // Each cell gives the played MIDI key. 0 leaves a rest.
        static readonly int[,] soloNight={
            {59,0,0,60,59,0,54,0},{55,0,0,0,52,0,0,54},
            {55,0,59,0,0,62,60,0},{59,0,0,0,0,54,58,0},
            {52,0,0,55,0,59,64,0},{63,0,0,0,59,0,57,0},
            {55,0,54,0,52,0,51,0},{54,0,0,0,0,0,51,0}
        };
        static readonly int[,] duoNight={
            {66,0,71,0,0,74,73,0},{69,0,0,64,0,66,69,0},
            {71,0,0,0,74,0,78,0},{76,0,73,0,0,0,69,0},
            {67,0,71,0,0,74,0,76},{73,0,0,69,0,0,66,0},
            {64,0,0,67,0,71,70,0},{73,0,70,0,66,0,0,0}
        };
        static readonly int[,] midnight={
            {28,35,40,43,47},{36,43,47,52,55},{33,40,45,48,52},{35,42,47,51,57},
            {28,35,40,43,47},{35,42,45,51,54},{36,43,48,52,55},{35,42,47,51,54}
        };
        static readonly int[,] handInHand={
            {35,42,47,50,54},{33,40,45,49,52},{31,38,43,47,54},{33,40,45,49,52},
            {31,38,43,47,50},{30,37,42,45,49},{28,35,40,43,47},{30,37,42,46,49}
        };
        static readonly int[] pressure={2,1,2,3,1,2,3,1};
        static readonly int[] answer={3,1,4,1,3,2,1,4};
        void Battle(int bar,int k,bool duo){
            int b=bar%8;int[,] voicing=duo?handInHand:midnight;
            int root=voicing[b,0];bool stronger=bar>=8;
            bool accent=duo?(k==0||k==3||k==4||k==6):(k==0||k==3||k==6);
            if(k==0){
                for(int i=2;i<=4;i++)Play(Strings,voicing[b,i]+(duo?12:0),.034f,7.4f,(i-3)*.74f,93*i);
                if(b==0||b==4)Play(Tom,0,.136f,0,.22f,70);
            }
            if(accent){
                Play(Drum,0,duo?.174f:.163f,0,0);
                Play(Bass,root,k==0?.161f:.125f,k==0?2.21f:1.37f,-.1f);
            }
            // Resonant floor tom and a pickup into every fourth bar.
            if(k==4||k==7&&b%2!=0)Play(Tom,0,duo?.11f:.084f,0,-.25f);
            if(k==2||k==6)Play(Tap,0,duo?.096f:.069f,0,.29f);
            if(duo||k%2!=0)Play(Hat,0,accent?.047f:.035f,0,-.58f);
            if(duo&&(k==1||k==5||stronger&&k==7)||b%4==3&&k>=6){
                Play(Hat,0,.044f,0,.65f,length/2);
                if(b%4==3)Play(Tap,0,.06f,0,-.64f,length/2);
            }
            int note=voicing[b,(duo?answer:pressure)[k]];
            Play(Bow,note,accent?.104f:.074f,duo?.46f:.72f,-.39f);
            if(duo||stronger&&k%2==0)Play(Bow,voicing[b,(k%2==0?2:3)]+(duo?12:0),.054f,.34f,.49f,length/2);
            int key=(duo?duoNight:soloNight)[b,k];
            if(key>0){
                Play(Reed,key+(stronger&&!duo?12:0),duo?.101f:.093f,k==0?2.15f:1.18f,.13f);
                if(stronger||duo)Play(Bow,key-12,.064f,.87f,.4f,102);
                if(duo&&stronger&&k%2==0)Play(Glass,key,.028f,1.8f,-.55f,length/2);
            }
        }
        // "Leave a light on". A sustained major ninth opens into a sparse
        // felt-piano duet. Its quiet final measure leaves room for dialogue.
        static readonly int[,] lamp={
            {38,45,54,61,64},{37,45,52,57,64},{35,42,50,57,62},{31,38,47,54,59},
            {40,47,55,59,66},{33,40,52,57,62},{38,45,54,57,64},{38,45,54,57,62},
            {31,38,47,54,59},{30,37,45,52,57},{35,42,50,54,61},{33,40,49,54,61},
            {31,38,47,50,57},{33,40,52,55,61},{38,45,54,61,64},{38,45,54,57,62}
        };
        static readonly int[,] rest={
            {73,0,0,69,0,0,66,0},{64,0,0,0,0,0,0,0},
            {62,0,0,0,66,0,69,0},{71,0,0,0,0,0,0,0},
            {67,0,0,66,0,64,0,0},{62,0,0,0,0,0,64,0},
            {69,0,0,0,66,0,0,0},{62,0,0,0,0,0,0,0},
            {0,0,71,0,0,74,0,0},{73,0,0,0,0,69,0,0},
            {66,0,0,0,62,0,0,0},{64,0,0,0,0,0,0,0},
            {0,0,67,0,0,71,69,0},{64,0,0,0,61,0,0,0},
            {62,0,0,0,0,66,0,0},{62,0,0,0,0,0,0,0}
        };
        void Release(int bar,int k,int sceneId){
            int b=(bar+(sceneId==11?8:sceneId==12?4:0))%16;
            bool resolve=b==7||b==15;
            if(k==0){
                Play(Piano,lamp[b,0],.121f,6.7f,-.25f);
                Play(Piano,lamp[b,1],.071f,5.8f,-.38f,819);
                if(!resolve||b==7)for(int i=2;i<=3;i++)
                    Play(Strings,lamp[b,i],sceneId==10?.028f:.034f,6.31f,i==2?-.65f:.65f,240*i);
                if(sceneId==12&&bar%4==0)Play(Glass,lamp[b,4]+12,.031f,4,.82f,1710);
            }
            if(!resolve){
                if(k==2)Play(Piano,lamp[b,2],.069f,4,-.38f,334);
                if(k==4&&sceneId!=10)Play(Piano,lamp[b,3],.052f,2.86f,.36f);
                if(k==5&&b%2==0)Play(Piano,lamp[b,4],.05f,2.12f,.61f,407);
            }
            int key=rest[b,k];
            if(key!=0){
                Play(Piano,key,.143f,k==0?4.17f:2.68f,.23f,k==0?783:117);
                if(sceneId==11&&k==0)Play(Piano,key-12,.057f,3.25f,-.66f,1149);
                if(sceneId==12&&k==0&&b%2==0)Play(Glass,key+12,.028f,2.78f,.62f,1520);
            }
        }

        void Event(){
            int s=current,k=beat%8,bar=beat/8,b=bar%8;
            if(s==13){
                // Bare accompaniment for the empty chair. Let the last bars breathe.
                int h=changes[2,bar];
                if(k==0){
                    Play(Felt,chords[h,0],.094f,5,-.28f);
                    Play(Strings,chords[h,2],.028f,6.3f,.51f,809);
                }
                if(k==2&&b!=7)Play(Piano,chords[h,3],.085f,3.6f,.42f,512);
                if(k==5&&b%2==0)Play(Felt,chords[h,1],.071f,2.1f,-.47f,376);
                beat=(beat+1)%128;until=length;return;
            }
            int ch=changes[s,bar],root=chords[ch,0];
            if(s==7||s==8||s>=10){
                if(s>=10)Release(bar,k,s);else Battle(bar,k,s==8);
                beat=(beat+1)%128;until=length;return;}
            bool action=s==4||s==5||s==7||s==8||s==9,quiet=s==2||s==3;
            bool intense=s==5||s==7||s==8||s==9;
            if(k==0){
                Play(Bass,root,action?.139f:.097f,action?2.5f:6.3f,0);
                for(int i=1;i<=3;i++)
                    Play(Strings,chords[ch,i],quiet?.054f:action?.032f:.04f,7.55f,(i-2)*.76f,113*i);
                if(s==6||s==10||s==11)Play(Felt,chords[ch,2],.078f,4,-.33f,224);
                if(s==12||s==0&&bar%4==0)Play(Glass,chords[ch,4]+12,.057f,4,.63f,802);
            }
            if(action){
                if(k==4||intense&&k==6)Play(Bass,root+(k==6?12:0),.117f,1.2f,0);
                if(k==0||k==4||s==9&&k==3||s==7&&k==5||s==8&&k==7)Play(Drum,0,intense?.155f:.104f,1,0);
                if(k==2||k==6)Play(Tap,0,intense?.074f:.045f,1,-.2f);
                if(k%2==1||intense)Play(Hat,0,k%2==1?.049f:.022f,1,.65f);
            }else if((s==3||s==2&&bar>2)&&(k==0||k==3)){
                Play(Drum,0,s==3?.107f:.05f,1,0);
                Play(Bass,root+12,.046f,1.3f,-.45f);}
            int finger=fingers[(s+bar/4)%4,k],tone=chords[ch,finger];
            if(!quiet&&((s!=6&&s!=10)||k%2==0)||quiet&&k%4==0){
                int playAs=action||s==1?Pluck:Felt;
                Play(playAs,tone+(s==7?-12:s==12?12:0),intense?.093f:quiet?.071f:.086f,action?.85f:1.63f,k%2==0?-.55f:.48f,k%2==0?0:s==1?676:141);
            }
            int motif=upper[(b+(s==1?4:s==4?2:s==5?6:0))%8,k];
            if(motif!=0&&(!quiet||k==0&&bar%2==0)){
                int pitch=chords[ch,motif]+(s==7||quiet?0:12);
                int voice=s==0||s==11||s==2?Felt:s==1||s==6||s==10||s==12?Glass:Reed;
                if(bar>=8&&voice!=Reed)voice=voice==Glass?Felt:Glass;
                Play(voice,pitch,quiet?.065f:.099f,k==0?1.67f:1.07f,.19f);
                if((s==9||s==8||s==12)&&k%2==0)
                    Play(Felt,pitch-12,.076f,1.5f,-.38f,204);
            }
            if((s==6||s==8||s==9||s==11||s==12)&&k%4==3)
                Play(Glass,chords[ch,k==3?3:2]+12,.044f,2,-.62f,453);
            if((s==5||s==3)&&k%2==1)Play(Hat,0,.04f,1,.52f);
            beat=(beat+1)%128;until=length;}
        static short PCM(float x){return (short)(28000*x/(1+.76f*Math.Abs(x)));}
        public void Render(short[] output,int request){
            for(int j=0;j<output.Length;j+=2){
                if(request!=current){
                    volume=Math.Max(0,volume-1f/(Hz*(request<0?.057f:request==10?.135f:.29f)));
                    if(volume==0){
                        if(request<0){output[j]=output[j+1]=0;continue;}
                        current=request;beat=until=limit=0;
                        length=(int)(Hz*30.0/bpm[current]);
                        Array.Clear(echoA,0,echoA.Length);Array.Clear(echoB,0,echoB.Length);}
                }else if(current<0){output[j]=output[j+1]=0;continue;}
                else volume=Math.Min(1,volume+1f/(Hz*(current==10?.16f:.42f)));
                if(until<=0)Event();until--;
                float l=0,r=0;
                for(int i=limit-1;i>=0;i--){
                    var n=notes[i];if(n.wait>0){n.wait--;continue;}
                    float value;
                    if(n.hit)value=n.wave[n.age];
                    else{
                        int p=(int)n.phase;
                        value=n.wave[p]+(n.wave[(p+1)&(N-1)]-n.wave[p])*(n.phase-p);
                        value=.77f*value+.23f*n.wave[(int)n.detune];
                        n.phase+=n.step;n.detune+=n.step*1.0031f;
                        if(n.phase>=N)n.phase-=N;if(n.detune>=N)n.detune-=N;}
                    if(n.age<n.attack)value*=n.age/(float)n.attack;
                    if(n.age>n.sustain)value*=(n.life-n.age)/(float)(n.life-n.sustain);
                    value*=n.amp;n.amp*=n.decay;l+=value*n.left;r+=value*n.right;
                    if(++n.age>=n.life){notes[i]=notes[--limit];notes[limit]=n;}
                }
                float aa=echoA[posA],bb=echoB[posB];
                echoA[posA]=r*.18f+bb*.31f;echoB[posB]=l*.16f+aa*.31f;
                if(++posA==echoA.Length)posA=0;if(++posB==echoB.Length)posB=0;
                output[j]=PCM((l+aa)*volume*.77f);output[j+1]=PCM((r+bb)*volume*.77f);
            }}
    }
}
