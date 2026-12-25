using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomNameUtil  
{

    public static string GetRandomName() {
        var firstNames = LoadingTable.Instance().Table.TableRandomName.DataList.FindAll((t) => { return t.NameType == 1; });
        var lastNames = LoadingTable.Instance().Table.TableRandomName.DataList.FindAll((t) => { return t.NameType == 2; });
        return firstNames[Random.Range(0, firstNames.Count)].Name + lastNames[ Random.Range(0,lastNames.Count)].Name;
    }

}
