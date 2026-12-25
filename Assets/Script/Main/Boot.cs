//using HybridCLR;
//using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using UniFramework.Event;
using UnityEngine;
using YooAsset;

public class Boot : MonoBehaviour
{
    /// <summary>
    /// 资源系统运行模式
    /// </summary>
    public EPlayMode PlayMode = EPlayMode.EditorSimulateMode;



    /// <summary>
    /// A list of names of hotfix DLLs. These DLLs are used for hot updates.
    /// </summary>
    static List<string> HotDllNames = new List<string>() { };

    /// <summary>
    /// A list of names of AOT (Ahead - Of - Time) metadata supplement DLLs. 
    /// These DLLs are used to supplement metadata for AOT assemblies.
    /// </summary>
    static List<string> AOTMetaAssemblyNames = new List<string>() { };


    private static Dictionary<string, byte[]> s_assetDatas = new Dictionary<string, byte[]>();

    private static Assembly _hotUpdateAss;

    private void Awake()
    {

        if (Application.isEditor)
        {
            //PlayMode = EPlayMode.EditorSimulateMode;
        }


#if !UNITY_EDITOR && UNITY_WEBGL
        PlayMode = EPlayMode.WebPlayMode;
#endif
#if UNITY_EDITOR
        PlayMode = EPlayMode.EditorSimulateMode;
#endif
        UniEvent.InitializeReset();
        Debug.Log($"资源系统运行模式：{PlayMode}");
        Application.targetFrameRate = 60;
        Application.runInBackground = true;
        DontDestroyOnLoad(this.gameObject);
    }

    IEnumerator Start()
    {
        print("boot start");
        // 游戏管理器
        GameManagerB.Instance.Behaviour = this;

        // 初始化事件系统
        UniEvent.Initalize();

        // 初始化资源系统
        YooAssets.Initialize();
         
        // 加载更新页面
        var go = GameObject.Find("PatchWindow");
        //GameObject.Instantiate(go);
        //print("boot start 1");
        // 开始补丁更新流程
        var operation = new PatchOperation("DefaultPackage", PlayMode);
        //print("boot start 2");
        YooAssets.StartOperation(operation);
        //print("boot start 3");
        yield return operation;
        //print("boot start 4");



        // 设置默认的资源包
        var gamePackage = YooAssets.GetPackage("DefaultPackage");
        YooAssets.SetDefaultPackage(gamePackage);

        //print("start snowscene");

        //var sceneHandler = YooAssets.LoadSceneAsync("snowscene");
        var sceneHandler = YooAssets.LoadSceneAsync("LoginScene");
        yield return sceneHandler.Task;
        sceneHandler.Release();

        //HotUpdateScript();

        //var gameAss = AppDomain.CurrentDomain.GetAssemblies().First(assembly => assembly.GetName().Name == "Assembly-CSharp");

        // 切换到主页面场景
        // SceneEventDefine.ChangeToLoginScene.SendEventMessage();

        //


    }

    async void HotUpdateScript()
    {
        /*
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            _hotUpdateAss = System.AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "Hot");

            Type entryType = _hotUpdateAss.GetType("HotEntry");
            entryType.GetMethod("Start").Invoke(null, null);
        }
        else { 
        
        
            if (!Application.isEditor)
            {

                //read all dll path
                var textAsset = Resources.Load<TextAsset>("AotPatchNames");
                var temp = JsonMapper.ToObject<List<string>>((textAsset as TextAsset).text);
                temp.ForEach(x => AOTMetaAssemblyNames.Add(x + ".dll.bytes"));
                textAsset = Resources.Load<TextAsset>("HotFixNames");
                HotDllNames = JsonMapper.ToObject<List<string>>((textAsset as TextAsset).text);


                await DownLoadScript();

                LoadMetadataForAOTAssemblies();
                LoadEntry();
            }







    #if !UNITY_EDITOR
            //_hotUpdateAss = Assembly.Load(ReadBytesFromStreamingAssets("Hot.dll.bytes"));
    #else
            _hotUpdateAss = System.AppDomain.CurrentDomain.GetAssemblies().First(a => a.GetName().Name == "Hot");
    #endif
            Type entryType = _hotUpdateAss.GetType("HotEntry");
            entryType.GetMethod("Start").Invoke(null, null);
        }
        */
    }

    public static byte[] ReadBytesFromStreamingAssets(string dllName)
    {
        return s_assetDatas[dllName];
    }
    void LoadEntry()
    {
        System.Reflection.Assembly assembly = null;

        var OrderHotDllNames = new List<string>() {
            "LoadingTable.dll.bytes",
            "EventMgr.dll.bytes",
            "Hot.dll.bytes",
        };
        OrderHotDllNames.ForEach((string name) =>
        {

            print(" load name: " + name);


#if !UNITY_EDITOR
            assembly = System.Reflection.Assembly.Load(GetAssetData(name));
            if (name.Equals("Hot.dll.bytes")) {
                _hotUpdateAss = assembly;
            }
#else
            //Editor meed not load dll
#endif
        });

    }

    async Task DownLoadScript()
    {
        var Allassets = new List<string>().Concat(HotDllNames).Concat(AOTMetaAssemblyNames);
        foreach (var dll in Allassets)
        {
            print(" loading dll: " + dll);
            string strdll = dll.Replace(".bytes", "");
            var handler = YooAsset.YooAssets.LoadAssetAsync<TextAsset>(strdll);
            await handler.Task;
            var textAss = (TextAsset)handler.AssetObject;// await YooAssetLoader.Instance.LoadAssetAsync<TextAsset>(YooAssetLoader.AssetRootPath + "Code/" + dll);
            byte[] fileData = textAss.bytes;
            s_assetDatas[dll] = fileData;
            Debug.Log($"dll:{dll}  size:{fileData.Length}");

        }
    }
    /*
    void LoadMetadataForAOTAssemblies()
    {
        HomologousImageMode mode = HomologousImageMode.SuperSet;
        foreach (var aotDllName in AOTMetaAssemblyNames)
        {
            byte[] dllBytes = GetAssetData(aotDllName);
            // 鍔犺浇assembly瀵瑰簲鐨刣ll锛屼細鑷姩涓哄畠hook銆備竴鏃ot娉涘瀷鍑芥暟鐨刵ative鍑芥暟涓嶅瓨鍦紝鐢ㄨВ閲婂櫒鐗堟湰浠ｇ爜
            LoadImageErrorCode err = RuntimeApi.LoadMetadataForAOTAssembly(dllBytes, mode);
            Debug.Log($"LoadMetadataForAOTAssembly:{aotDllName}. mode:{mode} ret:{err}");
        }
    }*/
    static byte[] GetAssetData(string dllName)
    {
        return s_assetDatas[dllName];
    }
    // Update is called once per frame
    void Update()
    {

        Shader.SetGlobalFloat("_PhysicTime", Time.unscaledTime);
    }
}
