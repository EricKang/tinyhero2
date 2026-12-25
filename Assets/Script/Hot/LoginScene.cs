using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.WebSockets;
using LitJson;
using TTSDK;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;
using UnityEngine.UI;
using YooAsset;

public class LoginScene : MonoBehaviour
{


    //public TMPro.TMP_InputField iptOpID;
    //public TMPro.TMP_InputField iptMsg;

    [SerializeField] public List<ServerData> serverList;

    public TMPro.TMP_InputField iptUserName;
    public TMPro.TMP_InputField iptPassword;

    public Button btnPrefab;

    public TMPro.TextMeshProUGUI currentServer;

    public Transform serverPanel;

    //public TMPro.TMP_InputField iptDebug;


    //public TMPro.TMP_InputField iptAVG;

    public Transform uiParent;


    public GameObject goParentIpt;

    // Start is called before the first frame update
    void Start()
    {
        //goLoginPanel.SetActive(true);
        //goDebugPanel.SetActive(false);
        InitAllData();

        //SoundManager.Instance().PlayBGM("main");

        //GameConfig.WEB_URL = PlayerPrefs.GetString("weburl", GameConfig.WEB_URL);
        //GameConfig.SOCKET_URL = PlayerPrefs.GetString("spclet", GameConfig.SOCKET_URL);

        if (Application.isEditor)
        {

            //GameConfig.WEB_URL = "http://192.168.1.200:8084";
            //GameConfig.SOCKET_URL = "ws://192.168.1.200:12346/ws";
        }
        


        iptUserName.text =PlayerPrefs.GetString("account", "");
        iptPassword.text = PlayerPrefs.GetString("password", "");

        /*btnPrefab.gameObject.SetActive(false);

        serverList.ForEach((t) =>
        {

            var go = Instantiate(btnPrefab.gameObject);
            go.transform.SetParent(serverPanel, false);
            go.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = t.name;

            go.GetComponent<Button>().onClick.AddListener(()=> {
                OnServerClick(t);
            }); go.SetActive(true);


        });
        RefreshServerInfo();*/
        //iptOpID.text = PlayerPrefs.GetString("iptOpID", "");
        //iptMsg.text = PlayerPrefs.GetString("iptMsg", "");

        //LoadingTable.Instance().Table.TableItemData.DataMap()

        /*
        if (!Application.isEditor) {
            serverPanel.gameObject.SetActive(false);
            currentServer.gameObject.SetActive(false);
            OnServerClick(serverList[1]);
        }*/


#if UNITY_WEBGL && !UNITY_EDITOR
        goParentIpt.SetActive(false);//关闭账号密码输入框
        /*
        string absoluteUrl = Application.absoluteURL;
        Debug.Log("Absolute URL from Application: " + absoluteUrl);

        if (!string.IsNullOrEmpty(absoluteUrl))
        {
            try
            {
                Uri uri = new Uri(absoluteUrl);
                Debug.Log($"Host: {uri.Host}, Port: {uri.Port}");
                //socketUrl = $"ws://{uri.Host}:{uri.Port}/ws";
                
                GameConfig.WEB_URL = $"http://{uri.Host}:{uri.Port}" + "/api";
                GameConfig.SOCKET_URL = $"ws://{uri.Host}:{uri.Port}/ws";
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to parse absolute URL: " + ex.Message);
            }
        }
        //GameConfig.WEB_URL = absoluteUrl + "/api";
        Debug.Log("GameConfig.WEB_URL : " + GameConfig.WEB_URL);
        Debug.Log("GameConfig.SOCKET_URL : " + GameConfig.SOCKET_URL);
        */
#endif

#if UNITY_ANDROID

        //GameConfig.WEB_URL = $"http://139.196.236.141:8083";
        //GameConfig.SOCKET_URL = $"ws://139.196.236.141:1024/ws";
#endif

    }

    void OnServerClick(ServerData serverData) {

        GameConfig.WEB_URL = "http://" + serverData.shotAddress;

        GameConfig.SOCKET_URL = "ws://" + serverData.longAddress+"/ws";
        print("GameConfig.WEB_URL:"+ GameConfig.WEB_URL);
        PlayerPrefs.SetString("weburl", GameConfig.WEB_URL);
        PlayerPrefs.SetString("spclet", GameConfig.SOCKET_URL);
        RefreshServerInfo();
    }

    void RefreshServerInfo() {
        string weburl = PlayerPrefs.GetString("weburl", GameConfig.WEB_URL);
        string socketurl = PlayerPrefs.GetString("spclet", GameConfig.SOCKET_URL);
        serverList.ForEach((t) =>
        {
            //print(("ws://" + t.longAddress + "/ws"));
            //print(socketurl);
            if (("ws://" + t.longAddress + "/ws").Equals(socketurl)) {
                currentServer.text = "当前选择的服务器："+t.name;
            }


        });
    }

    async void  InitAllData() {

        EventSystemLockUtil.LockUI();


        SDKManager.Instance();

        //加载预制体
        AssetHandle handler = YooAssets.LoadAssetAsync<GameObject>("LoadingTable");
        await handler.Task;
        handler.InstantiateSync();

        handler.Release();
        handler = YooAssets.LoadAssetAsync<GameObject>("SoundManager");
        await handler.Task;
        handler.InstantiateSync();

        handler.Release();
        /*
        //加载预制体
        handler = YooAssets.LoadAssetAsync<GameObject>("SoundManager");
        await handler.Task;

        handler.InstantiateSync();

        handler.Release();


        SoundManager.Instance().PlayBGM("main");
        */
        EventSystemLockUtil.UnLockUI();


        SoundManager.Instance().PlayBGM("last-war", 1.0f);
    }

    // Update is called once per frame
    void Update()
    {
        Shader.SetGlobalFloat("_PhysicTime", Time.unscaledTime);
        if (UserDataExtra.Instance().userBasic != null) {


            //print("val:" + UserDataExtra.Instance().userBasic.testVal);
        }
    }

    public void OnLoginClick() {
        /* Hashtable pms = new Hashtable ();
         pms.Add("file", "files.txt");
         string jsonVal = LitJson.JsonMapper.ToJson(new Dictionary<string, string>() { { "file", "files.txt" } });

         print(jsonVal);
        */
        //LitJson.JsonReader.



#if UNITY_EDITOR
        /*
        ServerListLayer.CreateUI(uiParent, "UI/prefabs/ServerListLayer", () => {

            DoLogin();


        });*/

        /**/

#endif
        /*
         
         */

        if (Application.isEditor)
        {
            DoLogin();
        }
        else {

            LoginToServer();
        }

        
    }

    void DoLogin() {


        Dictionary<string, string> pms = new Dictionary<string, string>();
        pms.Add("file", "files.txt");
        HttpUtil.Instance().RequestURL("/patch/requestFile", pms, (unityWebRequest) => {
            if (!string.IsNullOrEmpty(unityWebRequest.error)) {
                Debug.LogError(unityWebRequest.error);
            }
            Debug.Log("unityWebRequest.downloadHandler.text:" + unityWebRequest.downloadHandler.text);
            LitJson.JsonData jsonData = LitJson.JsonMapper.ToObject(unityWebRequest.downloadHandler.text);

            print(jsonData["data"]);
            //fileText2Table
            Hashtable hashtable = fileText2Table(jsonData["data"].ToString());

            string serverVer = hashtable["ver"].ToString();

            string filePath = Path.Combine(Application.dataPath, "Script/Hot/Entity/ver.txt");
            bool isDiff = false;
            if (File.Exists(filePath))
            {
                string ver = File.ReadAllText(filePath);

                if (serverVer != ver)
                {

                    isDiff = true;

                }

            }
            else
            {
                isDiff = true;
            }

            if (isDiff)
            {

                Debug.LogError("版本不一致，正在更新");

                hashtable.Remove("ver");

                List<string> keys = new List<string>();

                foreach (var k in hashtable.Keys)
                {
                    keys.Add(k.ToString());
                }


                DownloadList(keys, () =>
                {

                    File.WriteAllText(filePath, serverVer);


                    Debug.LogError("更新完成，请重新运行");
                });
            }
            else
            {
                LoginToServer();
                //SocketDelegate.Instance.StartConnect();
            }

            //new File();
        });

        print("OnLoginClick");

    }


    private void LoginToServer() {

        EventSystemLockUtil.LockUI();
        var pms = new Dictionary<string, string>() { { "account", iptUserName.text }, { "password", iptPassword.text } };

        if (!Application.isEditor)
        {
            TT.Login((code, anonymousCode, isLogin) =>
            {
                //string code, string anonymousCode, bool isLogin
                pms = new Dictionary<string, string>()
                {
                    { "code",code },
                    { "anonymousCode",anonymousCode },

                };
                DoLoginWithPms(pms);
            }, (errMsg) =>
            {
                ToastUI.ShowMessage(errMsg);
            });
        }
        else {
            DoLoginWithPms(pms);
        }


    }

    void DoLoginWithPms(Dictionary<string, string> pms) {

        HttpUtil.Instance().RequestURL("/Login/index",
            pms
            , (unityWebRequest) => {

                print("unityWebRequest.downloadHandler.text:" + unityWebRequest.downloadHandler.text);
                LitJson.JsonData jsonData = LitJson.JsonMapper.ToObject(unityWebRequest.downloadHandler.text);

                if (((int)jsonData["code"]) == 200)
                {
                    JsonData loginData = jsonData["data"];
                    print("token:" + loginData["token"].ToString());
                    print("account:" + loginData["account"].ToString());
                    print("password:" + loginData["password"].ToString());
                    PlayerPrefs.SetString("account", loginData["account"].ToString());
                    PlayerPrefs.SetString("password", loginData["password"].ToString());

                    SocketDelegate.Instance.StartConnect((long)loginData["uid"], loginData["token"].ToString());


                    UserDataExtra.Instance().SyncData(async () => {

                        string nextSceneName = "HomeScene";
                        if (UserDataExtra.Instance().userBasic.nickName.Equals(""))
                        {
                            nextSceneName = "StartStory";

                        }
                        //await YooAssets.LoadSceneAsync("HomeScene").Task;
                        await YooAssets.LoadSceneAsync(nextSceneName).Task;
                        EventSystemLockUtil.UnLockUI();
                        //StartCoroutine(SwitchToHomeScene()); 
                    }, (msg) => {
                        Debug.LogError(msg);
                    });

                }


            });
    }
    public void OnMailClick() {
        /*
        MailLayer.CreateLayer(uiParent, ()=> { 
        
        });*/

    }
     

    public void OnAvgClick() {



        //iptAVG
        /*
        AVGManager aVGManager = goAvg.GetComponent<AVGManager>();
        aVGManager.SetOnEnd(()=> {
            uiParent.gameObject.SetActive(true);
            Destroy(goAvg);
        });*/

    }

    public void OnSendMsgClick() {

        /*
        print("iptOpID " + iptOpID.text);
        print("iptMsg " + iptMsg.text);

        PlayerPrefs.SetString("iptOpID", iptOpID.text);
        PlayerPrefs.SetString("iptMsg", iptMsg.text);

        JsonData pms = null;
        if (!iptMsg.text.Equals("")) {
            pms = JsonMapper.ToObject(iptMsg.text);
        }

        SocketDelegate.Instance.SendAck( (GameOP)(int.Parse(iptOpID.text)), pms, (jdata)=> {

            print("返回成功：" + jdata.ToJson());

        },(msg)=> {


            print("返回错误："+msg);

        }  );*/

    }

    public void DebugEntity() {
        string jsonval = JsonMapper.ToJson(UserDataExtra.Instance());
        Debug.Log(  jsonval );
         
    }


    IEnumerator testValCor() {

        print("item 1:" + UserDataExtra.Instance().userItemList[0].itemCount);
        yield return new WaitForSeconds(5);
        print("item 1:" + UserDataExtra.Instance().userItemList[0].itemCount);
    }

    private void DownloadList(List<string> keys , UnityAction onend) {
        //string fileName = keys.RemoveAt(0);
        if (keys.Count == 0)
        {
            onend();
        }
        else {
            string k = keys[0];
            keys.RemoveAt(0);

            HttpUtil.Instance().RequestURL("/patch/requestFile", new Dictionary<string, string>() { { "file",k } }, (unityWebRequest) => {
                Debug.Log("unityWebRequest.downloadHandler.text:"+ unityWebRequest.downloadHandler.text);
                string filePath = Path.Combine(Application.dataPath, "Script/Hot/Entity/"+k);

                LitJson.JsonData jsonData = LitJson.JsonMapper.ToObject(unityWebRequest.downloadHandler.text);

                print(jsonData["data"]);

                File.WriteAllText(filePath, jsonData["data"].ToString());

                DownloadList(keys, onend);
            });

        }
    }

    Hashtable fileText2Table(string text) {
        string[] arr = text.Split('\n');
        Hashtable table = new Hashtable();
        foreach (var str in arr) {
            if (!string.IsNullOrEmpty(str)) {
                string[] fileArr = str.Split(':');
                table.Add(fileArr[0], fileArr[1]);
            }
        }
        return table;
    }


    [Serializable]
    public class ServerData
    {
        public string name;

        public string shotAddress;
        public string longAddress;
    }
}
