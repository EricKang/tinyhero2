using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Networking;

public class HttpUtil : MonoBehaviour
{

    static HttpUtil _httpUtil;
    public static HttpUtil Instance() {
        if (_httpUtil == null) {
            GameObject go = new GameObject("HttpUtil");
            _httpUtil = go.AddComponent<HttpUtil>();
            DontDestroyOnLoad(go);
        }
        return _httpUtil;
    }


    private IEnumerator Get(string _url, Dictionary<string, string> postData, UnityAction<UnityWebRequest> callback)
    {
        var downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        string jsonData = LitJson.JsonMapper.ToJson(postData);
        var uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonData));
        UnityWebRequest webRequest = new UnityWebRequest(_url, "GET", downloadHandler, uploadHandler);
        webRequest.SetRequestHeader("Content-Type", "application/json");
        yield return webRequest.SendWebRequest();
        callback(webRequest);
        webRequest.Dispose();
    }
    public class BypassCertificate : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData)
        {
            // 强制返回true，不校验证书合法性
            return true;
        }
    }

    private IEnumerator Post(string _url, Dictionary<string, string> postData, UnityAction<UnityWebRequest> callback)
    {
        var downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        if (postData != null)
        {
            string jsonData = LitJson.JsonMapper.ToJson(postData);
            var uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonData));
            UnityWebRequest webRequest = new UnityWebRequest(_url, "POST", downloadHandler, uploadHandler);
            webRequest.SetRequestHeader("Content-Type", "application/json");  
#if UNITY_EDITOR
            //webRequest.certificateHandler = new BypassCertificate();
#endif
            yield return webRequest.SendWebRequest();
            callback(webRequest);
            webRequest.Dispose();
        }
        else
        {
            //var uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes("{}"));
            UnityWebRequest webRequest = new UnityWebRequest(_url, "GET" );
            //webRequest.SetRequestHeader("Content-Type", "application/json");
            yield return webRequest.SendWebRequest();
            callback(webRequest);
            webRequest.Dispose();
        }
        
    }

    public void RequestURL(string url, Dictionary<string, string> postData, UnityAction<UnityWebRequest> callback)
    {

        string finalURL = GameConfig.WEB_URL + url;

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
            }
            catch (Exception ex)
            {
                Debug.LogError("Failed to parse absolute URL: " + ex.Message);
            }
        }
        if (absoluteUrl.EndsWith("/")) {
            absoluteUrl = absoluteUrl.Substring(0, absoluteUrl.Length - 1);
        }
        finalURL = absoluteUrl + "/api" + url;
*/
#endif
        
        //finalURL = "http://localhost:91/api" + url;
        Debug.Log("finalURL:"+ finalURL);
        StartCoroutine(Post(finalURL, postData, callback));


    }
    public void RequestBGURL(string url,  UnityAction<UnityWebRequest> callback)
    {

        //string finalURL = GameConfig.BG_URL + url;
         

        //StartCoroutine(GetRequest(finalURL,  callback));


    }

    IEnumerator GetRequest(string url, UnityAction<UnityWebRequest> callback)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(url))
        {
            // 发送请求并等待响应
            yield return webRequest.SendWebRequest();

            if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
                webRequest.result == UnityWebRequest.Result.ProtocolError)
            {
                Debug.LogError("Error: " + webRequest.error);
            }
            else
            {
                // 获取响应数据
                Debug.Log("Received: " + webRequest.downloadHandler.text);

                callback(webRequest);
            }
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
