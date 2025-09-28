using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowLayer : UILayer<WindowController>
{

    [SerializeField]
    private WindowPriorityMap priorityMap = null;


    private IUIControl currentWindow;
    private Stack<WindowHistoryEntry> history;
    private Queue<WindowHistoryEntry> queue;


    public Action RequestUIBlock;
    public Action RequestUIUnblock;


    private HashSet<IUITransition> transitioningUIs;

    class WindowHistoryEntry
    {
        public IUIControl ui;
        public IWindowProperties properties;

        public WindowHistoryEntry(IUIControl ui, IWindowProperties properties)
        { 
            this.ui = ui;
            this.properties = properties;
        }
    }

    public override void Initialize()
    {
        base.Initialize();
        queue = new Queue<WindowHistoryEntry>();
        history = new Stack<WindowHistoryEntry>();
        transitioningUIs = new HashSet<IUITransition>();
    }

    public override void ShowUI(IUIControl ui)
    {
        ShowUI<IWindowProperties>(ui, null);
    }

    public override void ShowUI<TUIProperties>(IUIControl ui, TUIProperties properties) 
    {
        IWindowProperties windowProperties = properties as IWindowProperties;
        if(ShouldEnqueue(ui, windowProperties))
            Enqueue(ui, windowProperties);
        else
            DoShow(ui, windowProperties);
    }

    private bool ShouldEnqueue(IUIControl ui, IWindowProperties properties)
    {
        WindowController window = ui as WindowController;
        if (currentWindow == null && queue.Count == 0)
            return false;
        if (properties != null && properties.WouldSuppressPrefabProperties)
            return properties.ShouldEnqueue;
        return window.Properties.ShouldEnqueue;
    }
    private void Enqueue(IUIControl ui, IWindowProperties properties)
    {
        queue.Enqueue(new WindowHistoryEntry(ui, properties));
    }
    private void DoShow(IUIControl ui, IWindowProperties properties)
    {
        if (currentWindow == ui)
        {
            Debug.LogWarning(
                   string.Format(
                       "[WindowUILayer] The requested WindowId ({0}) is already open! This will add a duplicate to the " +
                       "history and might cause inconsistent behavior. It is recommended that if you need to open the same" +
                       "screen multiple times (eg: when implementing a warning message pop-up), it closes itself upon the player input" +
                       "that triggers the continuation of the flow."
                       , ui.UIId));
        }

        if (ShouldHideCurrent(ui,properties))
        {
            currentWindow.Hide();
        }

        history.Push(new WindowHistoryEntry(ui, properties));

        ui.Show(properties);

        currentWindow = ui;
    }
    private bool ShouldHideCurrent(IUIControl ui, IWindowProperties properties)
    {
        return currentWindow != null
            && ((WindowController)currentWindow).Properties.ShouldHideWhenForegroundShowing
            && !((WindowController)ui).Properties.IsPopup;
    }

    public override void HideUI(IUIControl ui)
    {
        if (ui == currentWindow)
        {
            history.Pop();
            ui.Hide();

            currentWindow = null;

            if (queue.Count > 0)
            {
                ShowNextInQueue();
            }
            else if (history.Count > 0)
            {
                ShowPreviousInHistory();
            }
        }
        else
        {
            Debug.LogError(
                string.Format(
                    "[WindowUILayer] Hide requested on WindowId {0} but that's not the currently open one ({1})! Ignoring request.",
                    ui.UIId, currentWindow != null ? currentWindow.UIId : "current is null"));
        }
    }

    public override void HideAllUI()
    {
        base.HideAllUI();
        currentWindow = null;
        history.Clear();
    }
    private void ShowPreviousInHistory()
    {
        WindowHistoryEntry window = history.Pop();
        DoShow(window.ui,window.properties);
    }

    private void ShowNextInQueue()
    {
        WindowHistoryEntry window = queue.Dequeue();
        DoShow(window.ui, window.properties);
    }

    protected override void ProcessUIRegister(string uiId, WindowController ui)
    {
        base.ProcessUIRegister(uiId, ui);
        ui.ActionOnInTransitionBegin += OnTransitionBegin;
        ui.ActionOnOutTransitionBegin += OnTransitionBegin;
        ui.ActionOnInTransitionFinished += OnTransitionFinished;
        ui.ActionOnOutTransitionFinished += OnTransitionFinished;
    }

    protected override void ProcessUIUnregister(WindowController ui)
    {
        base.ProcessUIUnregister(ui);
        ui.ActionOnInTransitionBegin -= OnTransitionBegin;
        ui.ActionOnOutTransitionBegin -= OnTransitionBegin;
        ui.ActionOnInTransitionFinished -= OnTransitionFinished;
        ui.ActionOnOutTransitionFinished -= OnTransitionFinished;
    }

    private void OnTransitionBegin(IUITransition ui)
    {
        transitioningUIs.Add(ui);
        RequestUIBlock?.Invoke();
    }

    private void OnTransitionFinished(IUITransition ui)
    {
        transitioningUIs.Remove(ui);
        if(!IsUITransitionInProgress())
            RequestUIUnblock?.Invoke();
    }
    private bool IsUITransitionInProgress()
    {
        return transitioningUIs.Count > 0;
    }


    protected override void SetUIRenderPriority(WindowController ui)
    {
        ui.Properties.RenderPriority = priorityMap.LayerPriorityToRenderPriority(ui.Properties.WindowPriority);
    }

    public override int GetUIRenderPriority(IUITransform ui)
    {
        WindowController window = ui as WindowController;
        return window.Properties.RenderPriority;
    }
}
