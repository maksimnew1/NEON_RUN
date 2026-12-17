using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using System;
using System.Reflection;

// Creates settings using Unity's own serialization, not hand-written pipeline assets.
public static class NeonProjectSetup
{
    const string PipelinePath="Assets/Settings/NeonURP.asset";
    [InitializeOnLoadMethod]
    static void Schedule(){EditorApplication.delayCall+=FirstImport;}
    static void FirstImport()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        string key="NeonRunSetup_"+Application.dataPath;
        if(EditorPrefs.GetBool(key,false))return;
        EditorPrefs.SetBool(key,true);
        Setup();
        if(string.IsNullOrEmpty(SceneManager.GetActiveScene().path)&&!SceneManager.GetActiveScene().isDirty)
            EditorSceneManager.OpenScene("Assets/Scenes/00_Menu.unity");
    }
    [MenuItem("NEON RUN/Настроить проект")]
    public static void Setup()
    {
        try
        {
            if(!AssetDatabase.IsValidFolder("Assets/Settings"))AssetDatabase.CreateFolder("Assets","Settings");
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if(pipeline==null)
            {
                var renderer=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/NeonRenderer.asset");
                if(renderer==null){renderer=ScriptableObject.CreateInstance<UniversalRendererData>();AssetDatabase.CreateAsset(renderer,"Assets/Settings/NeonRenderer.asset");}
                // The factory method may be non-public in some URP package versions.
                var create=typeof(UniversalRenderPipelineAsset).GetMethod("Create",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(ScriptableRendererData)},null);
                pipeline=create!=null?(UniversalRenderPipelineAsset)create.Invoke(null,new object[]{renderer}):null;
                if(pipeline==null)
                {
                    pipeline=ScriptableObject.CreateInstance<UniversalRenderPipelineAsset>();
                    var so=new SerializedObject(pipeline);
                    var list=so.FindProperty("m_RendererDataList");
                    if(list==null)throw new System.Exception("URP renderer list not found");
                    list.arraySize=1;list.GetArrayElementAtIndex(0).objectReferenceValue=renderer;so.ApplyModifiedPropertiesWithoutUndo();
                }
                AssetDatabase.CreateAsset(pipeline,PipelinePath);
            }
            GraphicsSettings.defaultRenderPipeline=pipeline;
            QualitySettings.renderPipeline=pipeline;
        }
        catch(System.Exception e){Debug.LogWarning("NEON RUN: URP auto-setup unavailable; the city shader also supports built-in rendering. "+e.Message);}
        PlayerSettings.productName="NEON RUN - Last Route";PlayerSettings.companyName="Neon 13";
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
        EditorBuildSettings.scenes=new[]{
            new EditorBuildSettingsScene("Assets/Scenes/00_Menu.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/01_Yard.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/02_Rooftops.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/03_Canyon.unity",true),
            new EditorBuildSettingsScene("Assets/Scenes/04_Tower.unity",true)};
        AssetDatabase.SaveAssets();
    }
    [MenuItem("NEON RUN/Открыть главное меню")]
    public static void Menu()
    {if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene("Assets/Scenes/00_Menu.unity");}
    [MenuItem("NEON RUN/Открыть уровень 1")]
    public static void Yard(){Open(0);}
    [MenuItem("NEON RUN/Открыть уровень 2")]
    public static void Roof(){Open(1);}
    [MenuItem("NEON RUN/Открыть уровень 3")]
    public static void Canyon(){Open(2);}
    [MenuItem("NEON RUN/Открыть уровень 4")]
    public static void Tower(){Open(3);}
    static void Open(int i){if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene("Assets/Scenes/"+LevelData.Scenes[i]+".unity");}
    [MenuItem("NEON RUN/Построить трассу для просмотра")]
    public static void Preview()
    {
        if(EditorApplication.isPlaying){Debug.LogWarning("Stop Play Mode first.");return;}
        var boot=UnityEngine.Object.FindFirstObjectByType<GameBootstrap>();
        if(boot==null||boot.levelIndex<0){Debug.LogWarning("Open one of the four level scenes.");return;}
        var old=GameObject.Find("EDITOR_PREVIEW");
        if(old!=null)UnityEngine.Object.DestroyImmediate(old);
        var parent=new GameObject("EDITOR_PREVIEW");parent.tag="EditorOnly";
        new CityBuilder(LevelData.Get(boot.levelIndex),boot.levelIndex,parent.transform).Build();
        Selection.activeGameObject=parent;
        SceneView.lastActiveSceneView?.FrameSelected();
        Debug.Log("Preview generated. Delete preview before saving; the actual route is generated during Play.");
    }
    [MenuItem("NEON RUN/Удалить предпросмотр")]
    public static void DeletePreview(){var old=GameObject.Find("EDITOR_PREVIEW");if(old!=null)UnityEngine.Object.DestroyImmediate(old);}
}
