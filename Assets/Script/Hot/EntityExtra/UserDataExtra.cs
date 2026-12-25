using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using LitJson;
using System;
using System.Reflection;
using System.Threading.Tasks; 

public class UserDataExtra : UserData
{
    private static UserDataExtra _userDataExtra;

    private long serverOffset = 0;
     

    public static UserDataExtra Instance()
    {

        if (_userDataExtra == null)
            _userDataExtra = new UserDataExtra();
        return _userDataExtra;
    }
    private void onEntityUpdate(string eventCode, object objData)
    {
        JsonData jdata = (JsonData)objData;
        //Debug.Log("entityUpdate:"+ jdata.ToJson());
        // {"data":[{"!SENDUID":3,"data":{"testVal":609},"!id":3,"class":"UserBasic"}],"uid":3,"gameOP":1002,"ackNum":0,"msgId":199}
        JsonData data = jdata["data"];
        //EventMgr.Instance.AddListener("OnUserMailUpdate", OnUserMailUpdate);
        List<string> updateClasses = new List<string>();
        for (int i = 0; i < data.Count; i++)
        {


            JsonData entityData = data[i];

            string className = entityData["class"].ToString();
            long id = (long)entityData["!id"];
            JsonData updateValData = entityData["data"];

            FieldInfo[] fields = this.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance);

            foreach (FieldInfo field in fields)
            {

                if (field.FieldType.Name.Equals(className))
                {



                    object tarObj = field.GetValue(this);

                    FieldInfo fieldInfoId = tarObj.GetType().GetField("id", BindingFlags.Public | BindingFlags.Instance);
                    if ((long)fieldInfoId.GetValue(tarObj) == id)
                    {
                        UpdateObject(tarObj, updateValData);
                    }

                }
                else if (field.FieldType.IsGenericType && field.FieldType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    // 获取泛型参数的类型

                    Type[] genericArguments = field.FieldType.GetGenericArguments();
                    Type tType = genericArguments[0];

                    if (tType.Name.Equals(className))
                    {


                        object tarObj = FindItemById((IEnumerable)field.GetValue(this), id);
                        if (tarObj == null)
                        {
                            Debug.Log("没有这个对象");
                        }
                        else
                        {
                            UpdateObject(tarObj, updateValData);
                            //Debug.Log("修改完成");
                        }
                    }

                }


            }

            if (!updateClasses.Contains(className))
            {
                updateClasses.Add(className);
            }
        }
        updateClasses.ForEach(t =>
        {
            EventMgr.Instance.Emit("On" + t + "Update", null);
        });
    }

    void UpdateObject(object tarObj, JsonData updateValData)
    {
        foreach (string key in updateValData.Keys)
        {
            if (key.Equals("nullkeys"))
            {
                JsonData nullkeys = updateValData[key];
                Type type = tarObj.GetType();

                foreach (var k in nullkeys)
                {
                    //FieldInfo fieldInfo = FieldInfo
                    FieldInfo fieldInfo = type.GetField(k.ToString());
                    fieldInfo.SetValue(tarObj, null);
                }

            }
            else
            {

                FieldInfo fieldInfo = tarObj.GetType().GetField(key, BindingFlags.Public | BindingFlags.Instance);
                if (fieldInfo.FieldType == typeof(long))
                {
                    fieldInfo.SetValue(tarObj, (long)updateValData[key]);
                }
                else
                {
                    fieldInfo.SetValue(tarObj, updateValData[key].ToString());
                }
            }

        }
    }

    object FindItemById(IEnumerable list, long targetId)
    {
        // 获取 UserItem 类型的 Id 属性
        FieldInfo idProperty = null;
        foreach (var item in list)
        {
            if (idProperty == null)
            {
                // 第一次遍历时获取 Id 属性
                idProperty = item.GetType().GetField("id");
                if (idProperty == null)
                {
                    throw new InvalidOperationException("列表中对象的类型不包含 Id 属性");
                }
            }

            // 使用反射获取当前对象的 Id 值
            long id = (long)idProperty.GetValue(item);

            // 比较 Id 值
            if (id == targetId)
            {
                return item; // 找到目标对象
            }
        }

        return null; // 未找到目标对象
    }


    class MergeMissionMsg
    {
        public List<long> id;
        public List<long> uid;
        public List<long> mid;
        public List<long> num;
        public List<long> qtype;
        public List<long> state;
        public List<long> updateTime;
    }

    public UserMission GetMissionWithMid(int mid) {

        return this.userMissionList.Find((t) => t.mid == mid); ;
    }

    private void onMissionMsg(string eventCode, object objData)
    {
        JsonData jdata = (JsonData)objData;

        Debug.Log("onMissionMsg:" + jdata.ToJson());

        //jdata["data"]
        MergeMissionMsg mergeMissionMsg = JsonMapper.ToObject<MergeMissionMsg>(jdata["data"].ToJson());

        for (int i = 0; i < mergeMissionMsg.mid.Count; i++)
        {
            long mid = mergeMissionMsg.mid[i];
            bool isExist = false;
            foreach (var userMission in this.userMissionList)
            {
                if (userMission.mid == mid)
                {

                    isExist = true;
                    userMission.id = mergeMissionMsg.id[i];
                    userMission.num = mergeMissionMsg.num[i];
                    userMission.uid = mergeMissionMsg.uid[i];
                    userMission.state = mergeMissionMsg.state[i];
                    userMission.qtype = mergeMissionMsg.qtype[i];
                    userMission.updateTime = mergeMissionMsg.updateTime[i];

                }
            }
            if (isExist == false)
            {

                UserMission userMission = new UserMission();
                userMission.mid = mid;
                userMission.id = mergeMissionMsg.id[i];
                userMission.num = mergeMissionMsg.num[i];
                userMission.uid = mergeMissionMsg.uid[i];
                userMission.state = mergeMissionMsg.state[i];
                userMission.qtype = mergeMissionMsg.qtype[i];
                userMission.updateTime = mergeMissionMsg.updateTime[i];
                this.userMissionList.Add(userMission);
            }

        }

        /*.ForEach((mid) =>
        {
            bool isExist = false;
            foreach (var mission in this.userMissionList)
            {
                

            }
        });*/

        EventMgr.Instance.Emit("OnMissionMsg", null);

    }

    private void onEntityInsert(string eventCode, object objData)
    {
        JsonData jdata = (JsonData)objData;
        //Debug.Log("onEntityInsert:" + jdata.ToJson());
        //{"uid":3,"class":"UserItem","data":{"id":220001,"itemCount":3,"itemId":2},"gameOP":1003,"ackNum":0,"msgId":3}
        string className = jdata["class"].ToString();

        if (className.Equals("UserItem"))
        {
            this.userItemList.Add(JsonMapper.ToObject<UserItem>(jdata["data"].ToJson()));
        }

        EventMgr.Instance.Emit("On" + className + "Insert", null);
        EventMgr.Instance.Emit("On" + className + "Update", null);

    }
     
     
    void InitEvents()
    {
        EventMgr.Instance.AddListener((int)GameOP.S2C_ENTITY_UPDATE, this.onEntityUpdate);
        EventMgr.Instance.AddListener((int)GameOP.S2C_ENTITY_INSERT, this.onEntityInsert);
        EventMgr.Instance.AddListener((int)GameOP.S2C_MISSION_UPDATE, this.onMissionMsg);
    }

    //初始化没有被初始化的任务
    void InitEmptyMission() {
        //_userDataExtra 
        foreach (var missionCfg in LoadingTable.Instance().Table.TableMission.DataList) {
            //没有这个任务
            if (missionCfg.PreMission == 0) {
                if (this.userMissionList.Find((t) => { return t.mid == missionCfg.Id; }) == null)
                {
                    var userMission = new UserMission();
                    userMission.id = 0;
                    userMission.num = 0;
                    userMission.uid = this.userBasic.id;
                    userMission.state = 0;
                    userMission.mid = missionCfg.Id;
                    userMission.qtype = missionCfg.Type;
                    userMission.updateTime = 0;
                    this.userMissionList.Add(userMission);
                }
            }
            
        } 
    }


    public int ItemCount(int itemId) {

        for (int i = 0; i < this.userItemList.Count; i++) {
            if (this.userItemList[i].itemId == itemId) {
                return (int)this.userItemList[i].itemCount;
            }
        }

        return 0;
    
    }



    //获得主线任务
    public UserMission GetMainMission() {

        for (int i = 0; i < this.userMissionList.Count; i++) {
            UserMission userMission = this.userMissionList[i];
            //未完成的主线任务
            if (userMission.state < 2 && userMission.qtype == 1) {
                return userMission;
            }
        }
        /*
        for (int i = 0; i < LoadingTable.Instance().Table.TableMission.DataList.Count; i++) {
            Mission missionCfg = LoadingTable.Instance().Table.TableMission.DataList[i];
            //主线任务
            if (missionCfg.Type == 1) {
                UserMission userMission = this.userMissionList.Find((t)=> {
                    return t.mid == missionCfg.Id ;
                });
                if (userMission == null && missionCfg.PreMission == 0) {
                    userMission = new UserMission();
                    userMission.mid = missionCfg.Id;
                    userMission.num = 0;
                    userMission.state = 0;
                    return userMission;
                }
                if (userMission != null && userMission.state < 2)
                    return userMission;

            }
        }*/
        //LoadingTable.Instance().Table.tableM

        return null;
    }


    //获取服务器时间戳
    public long GetServerTime() {
        //UserDataExtra.Instance().systemData.serverTime
        return DateTimeOffset.Now.ToUnixTimeSeconds() - this.serverOffset;
        //return 0;
    }
     
     

    public bool IsMoneyEnough(List<List<int>> req) {

        for (int i = 0; i < req.Count; i++) {
            if (this.ItemCount(req[i][0]) < req[i][1]) {
                return false;
            }
        }

        return true;
    }

    public void  SyncData(UnityAction onsuccess,UnityAction<string> onerror)
    {
        //TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
        SocketDelegate.Instance.SendAck(GameOP.C2S_SYNC_USER_DATA, null, (jdata) =>
        {

            //JsonMapper.ToObject(this, jdata);
            //AssignJsonToObject(this, jdata);

            Debug.Log("jdata:" + jdata.ToJson());

            UserDataExtra userDataExtra = JsonMapper.ToObject<UserDataExtra>(jdata.ToJson());
            _userDataExtra = userDataExtra;

            
            long timestamp = DateTimeOffset.Now.ToUnixTimeSeconds();

            //JsonToObjectUpdater.UpdateObjectFromJsonData(this,jdata);
            _userDataExtra.InitEvents();
            //把未触发，需要初始化的任务初始化
            _userDataExtra.InitEmptyMission();



            onsuccess?.Invoke();
            //tcs.SetResult(true);

        }, (msg) =>
        {

            Debug.Log("msg:" + msg);
            //tcs.SetResult(false);
            onerror?.Invoke(msg);
        });
        //return await tcs.Task;
    }


    public string GetDefaultName(long uid,string nickName) {

        if (string.IsNullOrEmpty(nickName))
        {
            return "游客" + (uid / 10000);
        }
        else {
            return nickName;
        }
    
    } 
}
