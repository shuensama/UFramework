using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;


public interface IUITransform
{
    Transform UITransform { get; }
}

/// <summary>
/// 基本的UI控制接口，提供最基本UI界面的控制功能：显示与隐藏
/// </summary>
public interface IUIControl  : IUITransform
{ 
    string UIId { get; set; }

    bool IsVisible { get; }

    void Show();

    void Show(IUIProperties properties);
    void Hide();

    Action<IUIControl> ActionOnUIDestroyed { get; set; }
    Action<IUIControl> ActionOnUIHide { get; set; }
}

/// <summary>
/// 每个ui界面上需要挂载的控制器脚本，控制UI的显示，隐藏，动画等功能
/// </summary>
/// <typeparam name="TUIProperties"></typeparam>
public class UIController<TUIProperties> : MonoBehaviour, IUIControl, IUITransition where TUIProperties : IUIProperties
{
    [Header("UI Properties")]
    [Tooltip("UI界面属性")]
    [SerializeField]
    private TUIProperties properties;

    public TUIProperties Properties { get => properties; set => properties = value; }

    protected string uiId;
    public string UIId { get => uiId; set => uiId = value; }

    protected bool isVisible;
    public bool IsVisible => isVisible;

    protected Action<IUIControl> actionOnUIDestroyed;
    protected Action<IUIControl> actionOnUIHide;
    public Action<IUIControl> ActionOnUIDestroyed { get => actionOnUIDestroyed; set => actionOnUIDestroyed = value; }
    public Action<IUIControl> ActionOnUIHide { get => actionOnUIHide; set => actionOnUIHide = value; }

    public Transform UITransform => transform;

    [Header("UI Transitions")]
    [Tooltip("显示隐藏时是否播放动画")]
    [SerializeField]
    protected bool shouldAnimateWhenShowingAndHiding;

    [Tooltip("界面显示的动画")]
    [SerializeField]
    protected UIAnimation inTransition;
    [Tooltip("界面隐藏的动画")]
    [SerializeField]
    private UIAnimation outTransition;

    protected Action<IUITransition> actionOnInTransitionBegin;
    protected Action<IUITransition> actionOnOutTransitionBegin;
    protected Action<IUITransition> actionOnInTransitionFinished;
    protected Action<IUITransition> actionOnOutTransitionFinished;

    public UIAnimation InTransition => inTransition;
    public UIAnimation OutTransition => outTransition;
    public Action<IUITransition> ActionOnInTransitionBegin
    {
        get => actionOnInTransitionBegin;
        set => actionOnInTransitionBegin = value;
    }
    public Action<IUITransition> ActionOnOutTransitionBegin
    {
        get => actionOnOutTransitionBegin;
        set => actionOnOutTransitionBegin = value;
    }
    public Action<IUITransition> ActionOnInTransitionFinished
    {
        get => actionOnInTransitionFinished;
        set => actionOnInTransitionFinished = value;
    }
    public Action<IUITransition> ActionOnOutTransitionFinished
    {
        get => actionOnOutTransitionFinished;
        set => actionOnOutTransitionFinished = value;
    }




    protected virtual void Awake()
    {
        AddListeners();
    }

    protected virtual void OnDestroy()
    {
        ActionOnUIDestroyed?.Invoke(this);

        RemoveListeners();
        actionOnInTransitionBegin = null;
        actionOnOutTransitionBegin = null;
        actionOnInTransitionFinished = null;
        actionOnOutTransitionFinished = null;
        actionOnUIHide = null;
        actionOnUIDestroyed = null;
        
    }

    protected virtual void AddListeners()
    {

    }

    protected virtual void RemoveListeners()
    {
    }

    public void Show(IUIProperties properties)
    {
        Show((TUIProperties)properties);
    }
    public void Show(TUIProperties properties)
    {  
        if(properties!=null)
        {
            SetProperties(properties);
            OnPropertiesSet();
        }

        Show();
    }
    protected virtual void SetProperties(TUIProperties properties)
    {
        this.properties = properties;
    }
    protected virtual void OnPropertiesSet()
    {

    }

    public void Show()
    {
        
        OnTransitionInBegin();

        OnShowing();

        MakeSelfOnForeground();
        //激活UI的时机问题：
        //显示UI在动画前就应该激活UI，动画的前提是能看见UI，特殊情况是调整透明度
        //隐藏UI应该在动画播放完后再失活UI
        ActivateUI();

        if (ShouldAnimateWhenShowing())
            TransitionIn();
        else
            OnTransitionInFinished();

    }
    protected virtual void OnShowing()
    {
        
    }
    private void MakeSelfOnForeground()
    {
        transform.SetAsLastSibling();
    }
    public void TransitionIn()
    {
        //传入回调进入动画组件中,是因为动画可能用异步方法来做，需要等待动画完成才能调用
        //可能会有同步问题：动画没播放完就取消播放动画导致isVisible没有被正确设置
        //动画组件要保证播放动画中取消动画依然能够调用回调保证同步
        inTransition.Animate(transform, OnTransitionInFinished);
    }
    public void ActivateUI()
    {
        gameObject.SetActive(true);
    }
    public bool ShouldAnimateWhenShowing()
    {
        return !IsVisible && shouldAnimateWhenShowingAndHiding && InTransition != null;
    }
    protected virtual void OnTransitionInBegin()
    {
        actionOnInTransitionBegin?.Invoke(this);
    }
    protected virtual void OnTransitionInFinished()
    {
        isVisible = true;
        actionOnInTransitionFinished?.Invoke(this);
    }
    protected virtual void OnTransitionOutBegin()
    {
        actionOnOutTransitionBegin?.Invoke(this);
    }
    protected virtual void OnTransitionOutFinished()
    {
        //隐藏UI应该在动画播放完后再失活UI
        DeactivateUI();
        isVisible = false;
        actionOnOutTransitionFinished?.Invoke(this);
    }
    public void Hide()
    {
        OnTransitionOutBegin();
        OnHiding();

        if (ShouldAnimateWhenHiding())
            TransitionOut();
        else
            OnTransitionOutFinished();

    }


    public void TransitionOut()
    {
        outTransition.Animate(transform, OnTransitionOutFinished);
    }
    private bool ShouldAnimateWhenHiding()
    {
        return isVisible && shouldAnimateWhenShowingAndHiding && OutTransition != null;
    }
    protected virtual void OnHiding()
    {
        ActionOnUIHide?.Invoke(this);
    }
    public void DeactivateUI()
    {
        gameObject.SetActive(false);
    }








}