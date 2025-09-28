using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public enum WindowPriority
{
    Default = 0,
    Prior = 1,
    Popup = 2,
}
public interface IWindowProperties : IUIProperties
{
    WindowPriority WindowPriority { get; set; }
    bool ShouldEnqueue { get; set; }
    bool IsPopup { get; }
    bool ShouldHideWhenForegroundShowing { get ; set ; }
    bool WouldSuppressPrefabProperties { get; set; }

}

[Serializable]
public class WindowPriorityMap : UILayerPriorityMap<WindowPriority>
{

}
[Serializable]
public class WindowProperties : UIProperties , IWindowProperties 
{
    [SerializeField]
    private bool shouldEnqueue = false;
    public bool ShouldEnqueue { get => shouldEnqueue; set => shouldEnqueue = value; }

    public bool IsPopup { get => windowPriority == WindowPriority.Popup; }

    [SerializeField]
    private bool shouldHideWhenForegroundShowing = true;
    public bool ShouldHideWhenForegroundShowing { get => shouldHideWhenForegroundShowing; set => shouldHideWhenForegroundShowing = value;}

    [SerializeField]
    private WindowPriority windowPriority;
    public WindowPriority WindowPriority { get => windowPriority; set => windowPriority = value; }

    public bool WouldSuppressPrefabProperties { get; set; }
}
