using UnityEngine;
public class NeonAudio : MonoBehaviour
{
    public static NeonAudio Instance;
    AudioSource effects,music; AudioClip[] clips;
    float step;
    public void Init(int district)
    {
        Instance=this; effects=gameObject.AddComponent<AudioSource>();effects.playOnAwake=false;
        music=gameObject.AddComponent<AudioSource>();music.playOnAwake=false;music.loop=true;music.volume=.13f;
        clips=new[]{Tone("Jump",300,130,.13f),Tone("Dash",1100,120,.2f),Tone("Checkpoint",520,980,.3f),Tone("Token",800,1500,.18f),Tone("Error",180,65,.27f),Tone("Finish",440,1320,.65f),Tone("Step",90,40,.075f)};
        music.clip=Music(district);music.Play();
    }
    public void Effect(int n){if(clips!=null)effects.PlayOneShot(clips[n],.3f);}
    public void Steps(float speed,bool grounded)
    {if(grounded&&speed>2){step+=Time.deltaTime;if(step>.44f-speed*.021f){step=0;Effect(6);}}else step=0;}
    AudioClip Tone(string name,float a,float b,float duration)
    {
        int rate=22050,n=Mathf.RoundToInt(rate*duration);float[] data=new float[n];float phase=0;
        for(int i=0;i<n;i++){float t=(float)i/n;phase+=2*Mathf.PI*Mathf.Lerp(a,b,t)/rate;data[i]=Mathf.Sin(phase)*Mathf.Sin(Mathf.PI*t)*.55f;}
        var clip=AudioClip.Create(name,n,1,rate,false);clip.SetData(data,0);return clip;
    }
    AudioClip Music(int district)
    {
        int rate=22050;float beat=60f/(105+district*12);int n=(int)(rate*beat*16);float[] d=new float[n];
        float[] bass={55,55,65.406f,49};float[] arp={220,261.63f,329.63f,392,329.63f,261.63f,196,261.63f};
        for(int i=0;i<n;i++){float t=(float)i/rate;int b=(int)(t/beat);float f=t%beat;
            float kick=Mathf.Sin(2*Mathf.PI*(66*f+2*(1-Mathf.Exp(-35*f))))*Mathf.Exp(-19*f);
            float low=Mathf.Sin(2*Mathf.PI*bass[(b/4)%4]*t)*(.4f+.6f*Mathf.Exp(-4*f));
            float q=t%(beat/2);float note=Mathf.Sin(2*Mathf.PI*arp[(int)(t/(beat/2))%8]*q)*Mathf.Exp(-9*q);
            d[i]=.38f*kick+.18f*low+.13f*note;}
        var clip=AudioClip.Create("District synth "+district,n,1,rate,false);clip.SetData(d,0);return clip;
    }
    void OnDestroy(){if(Instance==this)Instance=null;}
}
