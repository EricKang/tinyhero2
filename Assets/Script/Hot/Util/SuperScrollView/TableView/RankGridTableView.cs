 
using System.Collections;
using System.Collections.Generic;
using UIKit;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RankGridTableView : UITableView, IUIGridViewDataSource, IUITableViewDelegate, IUITableViewDraggable, IUITableViewClickable//, IBeginDragHandler, IEndDragHandler
{
    //public ListGridCell testCell;

    private UITableViewAlignment alignment = UITableViewAlignment.LeftOrBottom;

    //创建操作
    //public UnityAction<int> prefabDelegate;

    //更新操作
    /*private LuaFunction updateLuaDelegate;

    //高度操作
    private LuaFunction heightLuaDelegate;

    //数量操作
    private LuaFunction countLuaDelegate;

    //每一行有多少个操作
    private LuaFunction numberOfColumnPerRowDelegate;

    private LuaFunction disapareLuaDelegate;
    
    private LuaFunction scrolledToBottomLuaDelegate;
    */
    //private ScrollRect _scrollRect;
    private bool isDragging = false;

    public UITableViewCell rankPrefab;
    public UITableViewCell headPrefab;
    public Transform bg;
    public Transform bgFollowContent;
    public UITableViewCellLifeCycle lifeCycle = UITableViewCellLifeCycle.RecycleWhenDisappeared;

    //public List<Profession> professes = new List<Profession>();
    public LitJson.JsonData arr;
    protected override void Awake()
    {
        base.Awake();

        dataSource = this;

        @delegate = this;

        clickable = this;



        //ReloadData();
    }

    protected override void Start()
    {
        base.Start();

        //_scrollRect = GetComponent<ScrollRect>();
    }
    /*
    public void InitData() {
        new List<Hashtable>() {
                new Hashtable() { { "title","table1" },{"list",new List<int>() { 1 ,2,3,4,5,6,7,8,9,0,1,2,3,1,3,1,2,2,3,4,5,6 } } },
                new Hashtable() { { "title","table2" },{"list",new List<int>() { 1 ,2,3,4,5,6,7,8,9,0,1,2,3,1,3,1,2,2,3,4,5,6 } } },
                new Hashtable() { { "title","table3" },{"list",new List<int>() { 1 ,2,3,4,5,6,7,8,9,0,1,2,3,1,3,1,2,2,3,4,5,6 } } },
        };
    }*/

    public void SetAlign(int align)
    {
        alignment = (UITableViewAlignment)align;
    }



    public UITableViewAlignment AlignmentOfCellsAtLastRow(UITableView grid)
    {
        //return UITableViewAlignment.Center;
        return alignment;// UITableViewAlignment.LeftOrBottom;
    }
    //传入预制体
    public UITableViewCell CellAtIndexInTableView(UITableView tableView, int index)
    {
        //object[] objs = prefabLuaDelegate.Call(index);
        //throw new System.NotImplementedException();
        if (index == 0) {
            return tableView.ReuseOrCreateCell(headPrefab, UITableViewCellLifeCycle.DestroyWhenDisappeared);
            //headPrefab
        }
        return tableView.ReuseOrCreateCell(rankPrefab, lifeCycle);// Instantiate(rankPrefab).GetComponent<UITableViewCell>();
        //return tableView.ReuseOrCreateCell(prefabDelegate.Invoke<int, UITableViewCell>(index),lifeCycle);
        //return tableView.ReuseOrCreateCell(testCell);
    }

    //消失的时候
    public void CellAtIndexInTableViewDidDisappear(UITableView tableView, int index)
    {
        //tableView.gameObject.SetActive(false);
        //throw new System.NotImplementedException();
        //disapareLuaDelegate.Invoke<GameObject, int, int>(tableView.GetLoadedCell<ListGridCell>(index).gameObject ,index);
        
        /*GameObject tarGO = tableView.GetLoadedCell<UITableViewCell>(index).gameObject;
        RankGOItem rankGOItem = tarGO.GetComponent<RankGOItem>();
        if (rankGOItem != null)
        {
            rankGOItem.RemoveAllObjs();
        }*/
    }

    //出现的时候
    public void CellAtIndexInTableViewWillAppear(UITableView tableView, int index)
    {
        //tableView.gameObject.SetActive(true);
        //throw new System.NotImplementedException();
        //tableView.GetLoadedCell<SampleGridCell>(index).UpdateData(_dataList[index], _mode);
        //;
        //updateLuaDelegate.Call(tableView.GetLoadedCell<ListGridCell>(index).gameObject, index);
        
        /*GameObject tarGO = tableView.GetLoadedCell<UITableViewCell>(index).gameObject;
        RankGOItem rankGOItem = tarGO.GetComponent<RankGOItem>();
        if (rankGOItem != null) {
            rankGOItem.LoadAllObjects();
            int rankIdx = index - 1;
            if (rankIdx >= 0) {
                Profession profession = professes[rankIdx];
                rankGOItem.txtRank.text = profession.Name;
                rankGOItem.txtScore.text = GetSocore(profession ).ToString();
            }
        }*/
    }

    //高度
    public float LengthForCellInTableView(UITableView tableView, int index)
    {
        //return heightLuaDelegate.Invoke<int, int>(index);// 300f;
        //throw new System.NotImplementedException();
        if (index == 0)
        {
            return 600;
        }
        else {
            return 1310;
        }
        
    }

    //有多少元素
    public int NumberOfCellsInTableView(UITableView tableView)
    {
        //throw new System.NotImplementedException();
        // return countLuaDelegate.Invoke<int>();
        return 3;// professes.Count + 1;
    }

    //每行多少个
    public int NumberOfColumnPerRow(UITableView grid, int rowIndex)
    {
        //throw new System.NotImplementedException();
        /*int count = 3 * (rowIndex + 1);
        if (count > 11)
            return count - 11;
        return 3;*/
        //return numberOfColumnPerRowDelegate.Invoke<int,int>(rowIndex);
        return 1;
    }

    public Camera TableViewCameraForInteractive(UITableView tableView)
    {
        //throw new System.NotImplementedException();
        return null;
    }

    public bool TableViewDragCellMovable(UITableView tableView)
    {
        //throw new System.NotImplementedException();
        return true;
    }

    public void TableViewOnBeginDrag(UITableView tableView, int? draggedIndex, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void TableViewOnDrag(UITableView tableView, int? draggedIndex, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void TableViewOnEndDrag(UITableView tableView, int? draggedIndex, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void TableViewOnPointerClickCellAt(UITableView tableView, int index, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void TableViewOnPointerDownCellAt(UITableView tableView, int index, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }

    public void TableViewOnPointerUpCellAt(UITableView tableView, int index, PointerEventData eventData)
    {
        //throw new System.NotImplementedException();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        CheckIfScrolledToBottom();
    }

    private void CheckIfScrolledToBottom()
    {
        if (!isDragging && scrollRect.verticalNormalizedPosition < 0f)
        {
            // 已经滑动到底部
            // Debug.Log("Scrolled to bottom");
            //scrolledToBottomLuaDelegate?.Invoke<int>();
        }
    }
    private void Update()
    {
        base.Update();
        bg.position = bgFollowContent.position;
    }
    public void DestroyCachedReusableCells()
    {
    }

    /*
    int GetSocore(Profession profession)
    {

        int score = 0;
        for (int i = 0; i < arr.Count; i++)
        {
            if ((int)arr[i]["id"] == profession.Id)
            {
                score = (int)arr[i]["score"];
            }
        }
        return score;
    }*/

    protected override void OnDestroy()
    {
        /*
        if(prefabLuaDelegate != null)
            prefabLuaDelegate.Dispose();
        if(updateLuaDelegate != null)
            updateLuaDelegate.Dispose();
        if(heightLuaDelegate != null)
            heightLuaDelegate.Dispose();
        if(countLuaDelegate != null)
            countLuaDelegate.Dispose();
        if(numberOfColumnPerRowDelegate != null)
            numberOfColumnPerRowDelegate.Dispose();*/
    }
}
