using System;
using System.Runtime.InteropServices;

partial class Love {
#if TEST
    void InitSound(){}
    void Sound(int n){}
    void StopSound(){}
#else
    // Short, original, non-musical cues. All sample and header memory remains
    // allocated from startup until waveOutReset returns the buffers on exit.
    sealed class SfxVoice : IDisposable {
        const int Hz=44100;
        [StructLayout(LayoutKind.Sequential,Pack=2)]
        struct WaveFormat {
            public ushort tag, channels;
            public uint samples, bytesPerSecond;
            public ushort alignment, bits, extra;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct WaveHeader {
            public IntPtr data;
            public uint length, recorded;
            public UIntPtr user;
            public uint flags,loops;
            public IntPtr next;
            public UIntPtr reserved;
        }
        [DllImport("winmm.dll")] static extern uint waveOutOpen(out IntPtr device,uint id,ref WaveFormat format,IntPtr cb,IntPtr instance,uint flags);
        [DllImport("winmm.dll")] static extern uint waveOutPrepareHeader(IntPtr device,IntPtr head,uint bytes);
        [DllImport("winmm.dll")] static extern uint waveOutWrite(IntPtr device,IntPtr head,uint bytes);
        [DllImport("winmm.dll")] static extern uint waveOutReset(IntPtr device);
        [DllImport("winmm.dll")] static extern uint waveOutUnprepareHeader(IntPtr device,IntPtr head,uint bytes);
        [DllImport("winmm.dll")] static extern uint waveOutClose(IntPtr device);
        static readonly uint size=(uint)Marshal.SizeOf(typeof(WaveHeader));
        static readonly int flagsAt=(int)Marshal.OffsetOf(typeof(WaveHeader),"flags");
        IntPtr dev,active;
        readonly IntPtr[] pcm=new IntPtr[7], headers=new IntPtr[7];
        readonly bool[] prepared=new bool[7];

        public bool Open(short[][] samples){
            WaveFormat format=new WaveFormat{tag=1,channels=1,samples=Hz,bytesPerSecond=2*Hz,alignment=2,bits=16};
            IntPtr handle;
            if(waveOutOpen(out handle,0xffffffff,ref format,IntPtr.Zero,IntPtr.Zero,0)!=0)return false;
            dev=handle;
            for(int j=0;j<7;j++){
                int len=samples[j].Length;
                pcm[j]=Marshal.AllocHGlobal(len*2);
                Marshal.Copy(samples[j],0,pcm[j],len);
                headers[j]=Marshal.AllocHGlobal((int)size);
                WaveHeader header=new WaveHeader{data=pcm[j],length=(uint)(len*2)};
                Marshal.StructureToPtr(header,headers[j],false);
                if(waveOutPrepareHeader(dev,headers[j],size)!=0)return false;
                prepared[j]=true;
            }
            return true;
        }
        public bool Play(int cue){
            if(dev==IntPtr.Zero)return false;
            if(active!=IntPtr.Zero&&(Marshal.ReadInt32(active,flagsAt)&1)==0)return false;
            if(waveOutWrite(dev,headers[cue],size)!=0)return false;
            active=headers[cue];
            return true;
        }
        public void Dispose(){
            if(dev==IntPtr.Zero)return;
            waveOutReset(dev);
            for(int i=0;i<7;i++){
                // Never free a block if a driver still holds it.
                if(prepared[i]&&waveOutUnprepareHeader(dev,headers[i],size)!=0)continue;
                if(headers[i]!=IntPtr.Zero)Marshal.FreeHGlobal(headers[i]);
                if(pcm[i]!=IntPtr.Zero)Marshal.FreeHGlobal(pcm[i]);
            }
            waveOutClose(dev);
            dev=active=IntPtr.Zero;
        }
        public static short[] Render(int id){
            int length=(int)(Hz*new double[]{.153,.150,.204,.263,.306,1.63,.68}[id]);
            short[] data=new short[length];
            Random rand=new Random(741+id);
            double filtered=0,phase=0;
            for(int i=0;i<length;i++){
                double sec=(double)i/Hz,u=(double)i/length,noise=rand.NextDouble()*2-1;
                filtered+=.086*(noise-filtered);
                double val;
                if(id==0){
                    // Metal ping: two inharmonic partials with a fast felt click.
                    val=.148*Math.Exp(-26*sec)*(Math.Sin(7101*sec)+.41*Math.Sin(12930*sec))+.065*noise*Math.Exp(-440*sec);
                }else if(id==1){
                    phase+=(200+505*u-93*u*u)*2*Math.PI/Hz;
                    val=(.11*Math.Sin(phase)+.14*filtered)*Math.Sin(Math.PI*u)*Math.Exp(-1.16*u);
                }else if(id==2){
                    phase+=(80+310*Math.Exp(-27*sec))*2*Math.PI/Hz;
                    val=(.176*Math.Sin(phase)+.32*filtered)*Math.Exp(-16*sec);
                }else if(id==3){
                    phase+=(520+460*(1-Math.Exp(-26*sec)))*2*Math.PI/Hz;
                    val=(.145*Math.Sin(phase)+.044*Math.Sin(1.98*phase)+.07*filtered)*Math.Exp(-12*sec);
                }else if(id==6){
                    double t0=sec<.245?sec:sec-.245;
                    double body=Math.Sin(2*Math.PI*(72*t0+.95*(1-Math.Exp(-44*t0))));
                    double tap=Math.Sin(2*Math.PI*141*t0)+.25*filtered;
                    val=(.36*body+.092*tap)*Math.Exp(-15*t0)*Math.Min(1,t0/.009)*(sec<.245?1:.8);
                }else if(id==5){
                    double swell=Math.Sin(Math.PI*u);
                    phase+=(260+98*swell+19*Math.Sin(sec*12))*2*Math.PI/Hz;
                    val=(.37*filtered+.022*Math.Sin(phase))*(.78+.22*Math.Sin(sec*17))*swell;
                }else{
                    phase+=(50+116*Math.Exp(-45*sec))*2*Math.PI/Hz;
                    val=(.28*Math.Sin(phase)+.33*filtered+.067*noise*Math.Exp(-60*sec))*Math.Exp(-12*sec);
                }
                double fade=Math.Min(1,sec/.003)*Math.Min(1,(length-i)/600.0);
                data[i]=(short)(val*fade*32000);
            }
            return data;
        }
    }
    SfxVoice[] voices;
    void InitSound(){
        if(voices!=null)return;
        try{
            short[][] samples=new short[7][];
            for(int i=0;i<7;i++)samples[i]=SfxVoice.Render(i);
            voices=new SfxVoice[4];
            for(int i=0;i<voices.Length;i++){
                voices[i]=new SfxVoice();
                if(!voices[i].Open(samples)){voices[i].Dispose();voices[i]=null;break;}
            }
        }catch(Exception){StopSound();}
    }
    void Sound(int n){
        if(mute||voices==null||n<0||n>=7)return;
        try{
            // No queue or waits. Overlapping jumps and rewards use independent voices.
            foreach(SfxVoice v in voices)if(v==null||v.Play(n))return;
        }catch(Exception){StopSound();}
    }
    void StopSound(){
        if(voices==null)return;
        foreach(SfxVoice v in voices)if(v!=null){try{v.Dispose();}catch(Exception){}}
        voices=null;
    }
#endif
}
