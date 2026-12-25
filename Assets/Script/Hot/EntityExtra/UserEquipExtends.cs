using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserEquipExtends
{
    //获取当前升级进度条
    public static int GetLvWithPos(this UserEquip userEquip,int pos)
    {
        /*PlayLv lvCfg = LoadingTable.Instance().Table.TablePlayLv.DataMap[(int)userExp.lv];
        return userExp.exp / (lvCfg.RequiredExperience * 1.0f);*/

        //LitJson.JsonData. userEquip.equips
        JsonData jsonArr = JsonMapper.ToObject(userEquip.equips);
        //return (int)userUnit.lv;
        return (int)jsonArr[pos];

    }

    public static cfg.Equip GetNextLvCfg(this UserEquip userEquip,int pos) {
        int lv = userEquip.GetLvWithPos(pos);
        
        return LoadingTable.Instance().Table.TableEquip.DataList.Find((t) => {
            return t.Lv == lv + 1 && t.Pos == pos;
        }); 
    }

    public static cfg.Equip GetLvCfg(this UserEquip userEquip, int pos)
    {
        int lv = userEquip.GetLvWithPos(pos);
        return LoadingTable.Instance().Table.TableEquip.DataList.Find((t) => {
            return t.Lv == lv && t.Pos == pos;
        }); 
    }

    public static int GetAttr(this UserEquip userEquip, int attrType) {

        int sum = 0;
        //if (attrType == 1) { //攻击力

            for (int i = 0; i < 6; i++) {
                var lvCfg = GetLvCfg(userEquip, i);
                if (lvCfg.Attrs == attrType) {
                    sum = sum + lvCfg.Num;
                }
            }

        //}

        return sum;
    }

}
