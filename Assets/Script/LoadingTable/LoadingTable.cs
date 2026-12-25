using System.Collections;
using System.Collections.Generic;
using System.IO;
using Bright.Serialization;
using UnityEngine;
using SimpleJSON;
using Sirenix.OdinInspector;
using System;

public class LoadingTable :MonoBehaviour
{
    private cfg.Tables tables;
    static LoadingTable _instance;


    [SerializeField] private List<TextAsset> alltableassets;
    public static LoadingTable Instance() {

        return _instance;


    }
    private void Awake()
    {
        _instance = this;
        this.tables = new cfg.Tables(LoadByteBuf);
        DontDestroyOnLoad(this);
    }
    /*
    public LoadingTable() {
        this.tables = new cfg.Tables(LoadByteBuf);
    }
    */

    public cfg.Tables Table {
        get { return this.tables; }
    }

    private  JSONNode LoadByteBuf(string file)
    {
        //return JSON.Parse(File.ReadAllText(Application.dataPath + "/AB_Datas/json/" + file + ".json", System.Text.Encoding.UTF8));
        //KeyValueData keyValueData = tableKeyValues.Find((t) => { return t.Key.Equals(file); });
        return JSON.Parse(alltableassets.Find((t) => { return t.name.Equals(file); }).text);
        //return JSON.Parse(File.ReadAllText(Application.dataPath + "/AB_Datas/json/" + file + ".json", System.Text.Encoding.UTF8));
    }
    /*
    [Serializable]
    public class KeyValueData
    {
        [TableColumnWidth(150)]
        public string Key;

        public TextAsset Value;
    }*/
}
