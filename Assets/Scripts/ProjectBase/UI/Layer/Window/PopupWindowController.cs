using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupWindowController : WindowController
{
    [SerializeField]
    private GameObject darkBackground;

    static private int popupWindowCount = 0;

    protected override void Awake()
    {
        base.Awake();
        Properties.WindowPriority = WindowPriority.Popup;
    }
    protected override void OnTransitionOutFinished()
    {
        base.OnTransitionOutFinished();
        popupWindowCount--;
        RefreshBackground();
    }
    protected override void OnTransitionInBegin()
    {
        base.OnTransitionInBegin();
        popupWindowCount++;
        RefreshBackground();
        MakeBackgroundOnForeground();
    }
    private void MakeBackgroundOnForeground()
    {
        darkBackground.transform.SetParent(transform,false);
    }    
    private void RefreshBackground()
    {
        if (popupWindowCount == 0)
            HideBackground();
        else
            DarkenBackground();
    }
    private void HideBackground()
    {
        darkBackground.SetActive(false);
    }
    private void DarkenBackground()
    {
        darkBackground.SetActive(true);
    }
}
