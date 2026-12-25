//using BestHTTP.WebSocket;
//using BestHTTP.WebSocket.Frames;
using System;
using LitJson;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using System.Collections;
using System.Collections.Generic;
using Common.Singleton;
using UnityWebSocket;

public class SocketDelegate : MonoSingleton<SocketDelegate>
{


    private int ackNum = 1;
    private int msgId = 1;
    private List<Pkg> listPkg = new List<Pkg>();
    static SocketDelegate _SocketDelegate;

    private long uid;
    private string token;

    private bool isLoginSuccess = false;

    private float lastSendTime = 0;
    private float lastRecover = -999;
    private float lastPing = 20;

    private Dictionary<int, CallBackEntity> calbackEntitys = new Dictionary<int, CallBackEntity>();

    WebSocket webSocket;

    public void StartConnect(long uid, string token)
    {

        this.uid = uid;
        this.token = token;
        this.isLoginSuccess = false;
        lastSendTime = -100f;


        string socketUrl = GameConfig.SOCKET_URL;

#if UNITY_WEBGL && !UNITY_EDITOR
/*
        string absoluteUrl = Application.absoluteURL;
        Debug.Log("Absolute URL from Application: " + absoluteUrl);
        if (!string.IsNullOrEmpty(absoluteUrl))
        {
            try
            {
                Uri uri = new Uri(absoluteUrl);
                Debug.Log($"Host: {uri.Host}, Port: {uri.Port}");
                socketUrl = $"ws://{uri.Host}:{uri.Port}/ws";
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to parse absolute URL: " + ex.Message);
            }
        } 
*/
#endif
        //socketUrl = "ws://localhost:91/ws";
        Debug.Log("socketUrl:"+ socketUrl);
        webSocket = new WebSocket(socketUrl);
        
        // 注册事件监听器
        webSocket.OnOpen += OnOpen;
        webSocket.OnMessage += OnMessage;
        webSocket.OnClose += OnClosed;
        webSocket.OnError += OnError;

        // 连接到服务器
        webSocket.ConnectAsync();
    }



    void OnOpen(object sender, OpenEventArgs e)
    {
        Debug.Log("WebSocket connected!");

        SendDirect(GameOP.C2S_LOGIN, 0, new Hashtable() { { "uid", uid }, { "token", this.token } });

    }

    private void Update()
    {
        if (this.isLoginSuccess)
        {
            //5S 超时
            if (Time.time - lastSendTime > 5)
            {
                if (listPkg.Count > 0)
                {
                    lastSendTime = Time.time;
                    Pkg pkg = listPkg[0];
                    SendDirect(pkg.op, pkg.pkgNum, pkg.data);
                }
            }
        }

        lastPing = lastPing - Time.deltaTime;
        if (lastPing < 0) {

            if (webSocket.ReadyState == WebSocketState.Open)
            {
                lastPing = 20;

                SendDirect(GameOP.C2S_PING, 0,new Hashtable());
            }
        }

        /*
        if (Input.GetKeyDown("a")) {
            if (webSocket.IsOpen) {
                webSocket.Close();
            }
        }*/

    }

    //直接发送
    void SendDirect(GameOP gameOP, int ackNum, object obj)
    {

        print("gameOP:"+ (int)gameOP);

        byte[] ackBytes = intToByte(ackNum);
        byte[] opBytes = intToByte((int)gameOP);

        string data = JsonMapper.ToJson(obj);
        print("发送:" + data);
        byte[] byteArray = Encoding.UTF8.GetBytes(data);

        byte[] newByteArray = new byte[ackBytes.Length + opBytes.Length + byteArray.Length];


        Array.Copy(ackBytes, 0, newByteArray, 0, ackBytes.Length);

        Array.Copy(opBytes, 0, newByteArray, 4, opBytes.Length);


        Array.Copy(byteArray, 0, newByteArray, 8, byteArray.Length);




        //WebSocketFrame frame = new WebSocketFrame(webSocket, WebSocketFrameTypes.Binary, newByteArray);

        //webSocket.Send(frame);

        webSocket.SendAsync(newByteArray);
    }

    /*public void SendAck(GameOP gameOP, Dictionary<string, object> data, UnityAction<LitJson.JsonData> onsuccess, UnityAction<string> onerror) {
      


    }*/

    //public async Task

    public void SendAck(GameOP gameOP, object obj, UnityAction<LitJson.JsonData> onsuccess, UnityAction<string> onerror)
    {

        if (obj == null)
        {
            obj = new Dictionary<string, object>();
        }
        ackNum = ackNum + 1;


        CallBackEntity callBackEntity = new CallBackEntity();
        callBackEntity.onsuccess = onsuccess;
        callBackEntity.onerror = onerror;

        this.calbackEntitys.Add(ackNum, callBackEntity);


        Pkg pkg = new Pkg();

        pkg.data = obj;
        pkg.pkgNum = ackNum;
        pkg.op = gameOP;

        listPkg.Add(pkg);

        //SendDirect(gameOP,this.ackNum,obj);

    }

    byte[] intToByte(int intValue)
    {

        // 手动将 int 转换为大端序字节数组
        byte[] intBytes = new byte[4];
        intBytes[0] = (byte)(intValue >> 24); // 最高位字节
        intBytes[1] = (byte)(intValue >> 16);
        intBytes[2] = (byte)(intValue >> 8);
        intBytes[3] = (byte)(intValue);       // 最低位字节

        return intBytes;
    }
    /*
    private void Socket_OnMessage(object sender, MessageEventArgs e)
    {
        if (e.IsBinary)
        {
            AddLog(string.Format("Receive Bytes ({1}): {0}", e.Data, e.RawData.Length));
        }
        else if (e.IsText)
        {
            AddLog(string.Format("Receive: {0}", e.Data));
        }
        receiveCount += 1;
    }*/

    void OnMessage(object sender, MessageEventArgs e)
    {
        string message = e.Data;
        Debug.Log("Message received from server: " + message);
        //第一个字节是操作
        /*int gameOp = int.Parse(message.Substring(0, 1));
        //第二个字节是Ack
        int gameAck = int.Parse(message.Substring(1, 1));
        */

        //后续的字节是数据
        //string data = message.Substring(2, message.Length - 2);
        JsonData jsonData = JsonMapper.ToObject(message);

        int gameOp = (int)jsonData["gameOP"];
        int ackNum = (int)jsonData["ackNum"];

        if (jsonData.Keys.Contains("msgId")) {
            int msgId = (int)jsonData["msgId"];

            //print("msgId:" + msgId);

            if (this.msgId != msgId)
            {
                if (Time.time - lastRecover < 10)
                {
                    UnityEngine.Debug.LogError("Message received from server 丢包了 正在恢复");
                    return;
                }
                UnityEngine.Debug.LogError("Message received from server 丢包了 请求恢复");
                lastRecover = Time.time;
                //恢复消息
                SendDirect(GameOP.C2S_RECOVER_DATA, 0, new Hashtable() { { "pkg", this.msgId } });
                return;
            }
            else {
                //消息+1
                this.msgId++;
            }

        }


        //如果是返回
        if (gameOp == (int)GameOP.S2C_LOGIN_RESULT)
        {
            if (int.Parse(jsonData["loginrs"].ToString()) == 1)
            {
                isLoginSuccess = true;

            }
        }
        else if (gameOp == (int)GameOP.S2C_RECORVER_COMPLETE) {
            lastRecover = -999;
        }
        else
        {

            //GameOP.S2C_ENTITY_UPDATE

            EventMgr.Instance.Emit(gameOp, jsonData);

            if (ackNum == 0)
                return;

            CallBackEntity entity = calbackEntitys[ackNum];
            calbackEntitys.Remove(ackNum);


            listPkg.RemoveAt(0);
            lastSendTime = -100f;
            int code = (int)jsonData["code"];

            if (code == 0)
            {
                if (entity.onsuccess != null)
                {
                    entity.onsuccess.Invoke(jsonData);
                }
            }
            else
            {

                if (entity.onerror != null)
                {
                    entity.onerror(jsonData["msg"].ToString());
                }
            }





        }
    }

    void OnClosed(object sender, CloseEventArgs e)
    {
        Debug.Log("onclose WebSocket closed with reason: " + e.Reason);
        if (Application.isPlaying )
        {
            //StartConnect(uid, token);
            StartCoroutine(DelayReConnect());
        }
    }

    IEnumerator DelayReConnect() {
        yield return new WaitForSeconds(1f);
        StartConnect(uid, token);
    }

    void OnError(object sender, ErrorEventArgs e)
    {
        Debug.LogError("WebSocket error: " + e.Message);
        webSocket.CloseAsync();
        CleanDelegate(webSocket);
        if (Application.isPlaying)
        {
            //StartConnect(uid, token);
            StartCoroutine(DelayReConnect());
        }
        //StartConnect(uid, token);
    }
    public void Close()
    {
        if (webSocket != null)
        {
            CleanDelegate(webSocket);
            webSocket.CloseAsync();
            webSocket = null;
        }
    }


    void OnDestroy()
    {
        // 关闭 WebSocket 连接
        if (webSocket != null)
        {
            CleanDelegate(webSocket);
            webSocket.CloseAsync();
            webSocket = null;
        }
    }

    void CleanDelegate(WebSocket webSocket)
    {

        // 注册事件监听器
        webSocket.OnOpen -= OnOpen;
        webSocket.OnMessage -= OnMessage;
        webSocket.OnClose -= OnClosed;
        webSocket.OnError -= OnError;


    }
    class Pkg
    {
        public GameOP op;
        public int pkgNum;
        public object data;
    }

    class CallBackEntity
    {
        public UnityAction<LitJson.JsonData> onsuccess;
        public UnityAction<string> onerror;
    }
}
