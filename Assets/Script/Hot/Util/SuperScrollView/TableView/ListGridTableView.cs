using System;
using System.Collections;
using System.Collections.Generic;
using UIKit;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ListGridTableView :  UITableView, IUIGridViewDataSource, IUITableViewDelegate, IUITableViewDraggable, IUITableViewClickable, IBeginDragHandler, IEndDragHandler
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
    public Func<int> heightFunc;
    public Func<int> countFunc;
    public Func<int, GameObject> prefabFunc;
    public UnityAction<GameObject,int> onShow;
    public UITableViewCellLifeCycle lifeCycle = UITableViewCellLifeCycle.RecycleWhenDisappeared;
    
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

    public void SetAlign(int align) {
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
        //return tableView.ReuseOrCreateCell(prefabDelegate.Invoke<int, UITableViewCell>(index),lifeCycle);
        //return tableView.ReuseOrCreateCell(testCell);
        return tableView.ReuseOrCreateCell(prefabFunc(index).GetComponent<UITableViewCell>(), lifeCycle);
    }

    //消失的时候
    public void CellAtIndexInTableViewDidDisappear(UITableView tableView, int index)
    {
        //throw new System.NotImplementedException();
        //disapareLuaDelegate.Invoke<GameObject, int, int>(tableView.GetLoadedCell<ListGridCell>(index).gameObject ,index);
    }

    //出现的时候
    public void CellAtIndexInTableViewWillAppear(UITableView tableView, int index)
    {
        //throw new System.NotImplementedException();
        //tableView.GetLoadedCell<SampleGridCell>(index).UpdateData(_dataList[index], _mode);
        //;
        //updateLuaDelegate.Call(tableView.GetLoadedCell<ListGridCell>(index).gameObject, index);
        onShow(tableView.GetLoadedCell<UITableViewCell>(index).gameObject, index);
    }

    //高度
    public float LengthForCellInTableView(UITableView tableView, int index)
    {
        //return heightLuaDelegate.Invoke<int, int>(index);// 300f;
        //throw new System.NotImplementedException();
        return heightFunc();
    }

    //有多少元素
    public int NumberOfCellsInTableView(UITableView tableView)
    {
        //throw new System.NotImplementedException();
        return countFunc();
       // return countLuaDelegate.Invoke<int>();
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

    /*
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
    }*/

    public void DestroyCachedReusableCells()
    {
    }
    protected override void OnDestroy() {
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
