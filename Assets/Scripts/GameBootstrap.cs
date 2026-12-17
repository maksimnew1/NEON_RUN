using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public class GameBootstrap : MonoBehaviour
{
    public int levelIndex=-1;
    void Awake()
    {
        var preview=GameObject.Find("EDITOR_PREVIEW");if(preview!=null){preview.SetActive(false);Destroy(preview);}
        Application.targetFrameRate=60;
        Time.timeScale=1;
        QualitySettings.vSyncCount=0;
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
        RenderSettings.fogColor=new Color(.025f,.055f,.10f);
        RenderSettings.fogDensity=.012f;
        if(FindFirstObjectByType<EventSystem>()==null)
        {
            var es=new GameObject("Event System");es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }
        var cam=new GameObject("Main Camera");cam.tag="MainCamera";var c=cam.AddComponent<Camera>();
        c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=RenderSettings.fogColor;c.nearClipPlane=.1f;c.farClipPlane=190;c.fieldOfView=70;
        cam.AddComponent<AudioListener>();
        if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset)
        {
            c.allowHDR=true;c.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            var volume=new GameObject("Neon Bloom").AddComponent<Volume>();volume.isGlobal=true;
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();
            var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.65f);bloom.threshold.Override(1.05f);bloom.scatter.Override(.55f);
            volume.sharedProfile=profile;
        }
        var sun=new GameObject("Cool ambient key").AddComponent<Light>();sun.type=LightType.Directional;sun.intensity=.7f;sun.color=new Color(.5f,.7f,1);sun.transform.rotation=Quaternion.Euler(55,-30,0);
        if(levelIndex<0)
        {
            var menu=new GameObject("Main Menu",typeof(RectTransform)).AddComponent<HUDController>();menu.Init(null);menu.MainMenu();return;
        }
        var flow=new GameObject("Level Flow").AddComponent<LevelFlowManager>();
        flow.Init(levelIndex,c);
    }
}
