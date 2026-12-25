using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using TTSDK;
using UnityEngine.UI;
using cfg;
using System.Linq;

public class SelectSkillPanel : MonoBehaviour
{

    public GameObject skillNodePrefab;

    public Transform layoutTransform;

    public GameObject confirmButton;
    public GameObject switchButton;
    private GameObject currentSel;
    private List<GameObject> cachedSkills = new List<GameObject>();

    private List<GameSkill> selSkills = new List<GameSkill>();

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //goSelected
        confirmButton.GetComponent<Button>().interactable = currentSel != null;
    }

    public void DisplaySkills()
    {


        gameObject.SetActive(true);
        cachedSkills.ForEach((GameObject go) => {
            Destroy(go);
        });

        cachedSkills = new List<GameObject>();

        StartCoroutine(DoDisplaySkillsAnim());
    }

    public void HideMe() {
        gameObject.SetActive(false);
    }

    public IEnumerator DoDisplaySkillsAnim()
    {

        //LoadingTable.Instance().Table.TableGameSkill.DataList.ForEach();
        var enableSkills = LoadingTable.Instance().Table.TableGameSkill.DataList.FindAll((t) =>
        {
            if (t.Uniq == 0)
            {
                return true;
            }
            else
            {

                var sel = selSkills.Find((t1) =>
                {
                    return t.SkillId == t1.SkillId;
                });
                //没选过的
                if (sel != null) {
                    
                    return false;
                }


                return true;
            }
        });
        //找到依赖的
        enableSkills = enableSkills.FindAll((t) =>
        {
            if (t.Parent == 0)
            {
                return true;
            }
            else {


                var sel = selSkills.Find((t1) =>
                {
                    return t.Parent == t1.SkillId;
                });
                if (sel != null)
                    return true;

                return false;
            }
            
        });


        enableSkills = RandomSelectSkillByWeight(enableSkills,3);

        LoadingTable.Instance().Table.TableGameSkill.DataList.ForEach((t)=> {
            if (t.Test == 1) {
                enableSkills.RemoveAt(0);
                enableSkills.Add(t);
            }   
        });

        List<LvupSkillCfg> finalSkills = new List<LvupSkillCfg>();
        for (int i = 0; i < enableSkills.Count; i++) {
            var gameSkillCfg = enableSkills[i];
            LvupSkillCfg skillCfg = new LvupSkillCfg();
            skillCfg.id = gameSkillCfg.Id;
            skillCfg.name = gameSkillCfg.Name;
            skillCfg.descr = gameSkillCfg.Descr;
            skillCfg.icon = gameSkillCfg.Icon;

            skillCfg.gradle = (LvupSkillCfg.Gradle)gameSkillCfg.Gradle;
            skillCfg.lvupType = (LvupSkillCfg.LvupType)gameSkillCfg.LvupType;
            skillCfg.valPct = gameSkillCfg.Val;
            skillCfg.skillType = (LvupSkillCfg.SkillType)gameSkillCfg.SkillType;
            skillCfg.lvupSkill = (LvupSkillCfg.SkillType)gameSkillCfg.SkillType;
            skillCfg.skillLvupType = (LvupSkillCfg.SkillLvupType)gameSkillCfg.SkillLvupType;
            skillCfg.shootSkillAddSpeedVal = gameSkillCfg.Val;
            skillCfg.AroundAttackSkillAddRangeVal = gameSkillCfg.Val;
            skillCfg.AroundAttackSkillAddFrequencyVal = gameSkillCfg.Val;
            skillCfg.RockSkillSkillAddFrequencyVal = gameSkillCfg.Val;
            skillCfg.RockSkillSkillAddDurationVal = gameSkillCfg.Val;
            skillCfg.FireExplosionVal = gameSkillCfg.Val;
            skillCfg.DRONE_BULLET = gameSkillCfg.Val;
            skillCfg.LightingCD = gameSkillCfg.Val;
            finalSkills.Add(skillCfg);

        }


        for (int i = 0; i < finalSkills.Count; i++)
        {
            GameObject goSkillNode = Instantiate(skillNodePrefab);

            goSkillNode.SetActive(true);

            goSkillNode.transform.SetParent(layoutTransform, false);

            cachedSkills.Add(goSkillNode);
            goSkillNode.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            goSkillNode.transform.DOScale(1f, 0.3f).SetUpdate(true);

            goSkillNode.GetComponentInChildren<SkillSelectNode>().SetSelected(false);

            goSkillNode.GetComponentInChildren<SkillSelectNode>().InitData(finalSkills[i]);

            yield return new WaitForSecondsRealtime(0.1f);
        }
        yield return null;

        /*
        List< LvupSkillCfg> skills = NumUtil.Instance().lvupSkillCfgs;

        List<LvupSkillCfg> enbledSkills = new List<LvupSkillCfg>();

        for (int i = 0; i < skills.Count; i++) {

            LvupSkillCfg lvupSkillCfg = skills[i];

            if (lvupSkillCfg.lvupType == LvupSkillCfg.LvupType.新技能)
            {
                SkillBase skillBase = GamePlayerController.Instance().runningSkills.Find((SkillBase skillBase) =>
                {

                    return skillBase.skillType == lvupSkillCfg.skillType;

                });

                if (skillBase == null)
                {
                    enbledSkills.Add(lvupSkillCfg);
                }
            }
            else if (lvupSkillCfg.lvupType == LvupSkillCfg.LvupType.升级技能) { 
                
                SkillBase skillBase = GamePlayerController.Instance().runningSkills.Find((SkillBase skillBase) =>
                {

                    return skillBase.skillType == lvupSkillCfg.lvupSkill;

                });

                if (skillBase != null) {
                    enbledSkills.Add(lvupSkillCfg);
                }
            
            }
            else
            {
                enbledSkills.Add(lvupSkillCfg);
            }
        }



        List<LvupSkillCfg> testingSkills = new List<LvupSkillCfg>();

        foreach (var skill in enbledSkills) {
            if (skill.isTesting) {
                testingSkills.Add(skill);
            }
        }
         
        List<LvupSkillCfg> finalSkills = new List<LvupSkillCfg>();
        int testCount = 0;
        while (finalSkills.Count < 3) {
            testCount++;
            int randRate = Random.RandomRange(0, 10000);
            LvupSkillCfg.Gradle gradle = LvupSkillCfg.Gradle.White;
            if (randRate > 4000 && randRate <= 7000)
            {
                gradle = LvupSkillCfg.Gradle.Blue;
            }
            else if (randRate > 7000 && randRate < 9000) {
                gradle = LvupSkillCfg.Gradle.Purple;
            } else if (randRate >= 9000) {
                gradle = LvupSkillCfg.Gradle.Gold;
            }

            List<LvupSkillCfg> filterGradleSkills = enbledSkills.FindAll((LvupSkillCfg lvcfg) => {
                return lvcfg.gradle == gradle;
            });

            if (filterGradleSkills.Count > 0) {
                
                int idx = Random.Range(0, filterGradleSkills.Count);
                finalSkills.Add(filterGradleSkills[idx]);
                enbledSkills.Remove(filterGradleSkills[idx]);
            }

            //enbledSkills.RemoveAt( Random.Range(0, enbledSkills.Count) );

        }

        if (testingSkills.Count > 0) {
            finalSkills.AddRange(testingSkills);
        }
        currentSel = null;

        for (int i = 0; i < finalSkills.Count ; i++)
        {
            GameObject goSkillNode = Instantiate(skillNodePrefab);

            goSkillNode.SetActive(true);

            goSkillNode.transform.SetParent(layoutTransform, false);

            cachedSkills.Add(goSkillNode);
            goSkillNode.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
            goSkillNode.transform.DOScale(1f, 0.3f).SetUpdate(true);

            goSkillNode.GetComponentInChildren<SkillSelectNode>().SetSelected(false);

            goSkillNode.GetComponentInChildren<SkillSelectNode>().InitData(finalSkills[i]);

            yield return new WaitForSecondsRealtime(0.1f);
        } 
    
        */
    }

    private void OnEnable()
    {
        //switchButton.SetActive(true);
        switchButton.GetComponent<Button>().interactable = true;
    }
    public void OnConfirmClick() {
        //currentSel
        OnSkillClick(currentSel);
    }
    public void OnSwitchClick() {

        /*
        AdsInitializer.Instance().PlayRewardADS((bool isSuccess) => {
            //loadingADPanel.SetActive(false);
            if (isSuccess)
            {

                switchButton.SetActive(false);
                DisplaySkills();
            }
            else
            {



            }
        });*/

        UnityAction onend = () =>
        {

            //switchButton.SetActive(false);
            switchButton.GetComponent<Button>().interactable = false;
            DisplaySkills();
        };


        if (Application.isEditor)
        {
            onend();
        }
        else
        { 
            UnityAction onendAction = onend;

            var param = new CreateRewardedVideoAdParam { AdUnitId = "1ip2e31v7m3403dd5i" };
            TTRewardedVideoAd ad1 = TT.CreateRewardedVideoAd(param);

            ad1.OnLoad += () =>
            {

            };
            ad1.OnClose += (succ, code) =>
            {
                if(succ)
                    onendAction();
            };
            ad1.Show();
        }
    }

    public void OnSkillClick(GameObject goSelected) {
        currentSel = goSelected;
        cachedSkills.ForEach((GameObject go) =>
        {
            if (go == goSelected)
            {
                var retCfg = go.GetComponentInChildren<SkillSelectNode>().SetSelected(true);
                if (retCfg != null) {
                    this.selSkills.Add(LoadingTable.Instance().Table.TableGameSkill.DataList.Find((t)=> {
                        return t.Id == retCfg.id;
                    }));
                }
            }
            else {
                go.GetComponentInChildren<SkillSelectNode>().SetSelected(false);
            }
            
        });
        
    }

    /// <summary>
    /// 根据权重Weight随机选出最多3个技能，不重复
    /// </summary>
    /// <param name="enableSkills">候选技能列表</param>
    /// <param name="count">要抽取数量，这里固定3</param>
    /// <returns>随机选中的技能列表</returns>
    public static List<GameSkill> RandomSelectSkillByWeight(List<GameSkill> enableSkills, int count = 3)
    {
        List<GameSkill> result = new List<GameSkill>();
        if (enableSkills == null || enableSkills.Count == 0)
            return result;

        // 复制一份，防止修改原列表
        List<GameSkill> tempList = new List<GameSkill>(enableSkills);
        System.Random random = new System.Random();

        for (int i = 0; i < count; i++)
        {
            if (tempList.Count == 0) break;

            // 计算总权重
            int totalWeight = tempList.Sum(skill => skill.Weight);
            if (totalWeight <= 0)
            {
                // 所有权重都是0时，纯随机
                int randomIndex = random.Next(tempList.Count);
                result.Add(tempList[randomIndex]);
                tempList.RemoveAt(randomIndex);
                continue;
            }

            // 权重随机
            int randValue = random.Next(totalWeight);
            int currentSum = 0;
            GameSkill selected = null;
            int selectIndex = -1;
            for (int j = 0; j < tempList.Count; j++)
            {
                currentSum += tempList[j].Weight;
                if (randValue < currentSum)
                {
                    selected = tempList[j];
                    selectIndex = j;
                    break;
                }
            }

            if (selected != null)
            {
                result.Add(selected);
                tempList.RemoveAt(selectIndex); // 已经选中的不再参与后续抽取，保证不重复
            }
        }
        return result;
    }
}
