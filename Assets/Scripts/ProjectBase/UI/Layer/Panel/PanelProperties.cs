using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PanelPriority
{
    Default = 0,
    Prior = 1,
    Tutorial = 2,
    Blocker = 3,
}
public interface IPanelProperties :IUIProperties
{ 
    public PanelPriority PanelPriority { get; set; }
}

[Serializable]
public class PanelPriorityMap : UILayerPriorityMap<PanelPriority>
{

}

[Serializable]
public class PanelProperties : UIProperties , IPanelProperties
{
    [SerializeField]
    private PanelPriority panelPriority;

    public PanelPriority PanelPriority { get => panelPriority; set => panelPriority = value;}
}
