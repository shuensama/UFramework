using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IUIRenderPriority
{
    int RenderPriority { get; set; }

}
public interface IUIProperties : IUIRenderPriority
{
    
}

/// <summary>
/// 面板的属性
/// 可以涵盖一些UI相关的组件
/// 也可以用来包含一些影响UI在层级中如何规则的外在状态
/// 设计这个属性的目的是为了方便在Unity的监视面板中配置面板的属性
/// </summary>
[Serializable]
public class UIProperties : IUIProperties
{
    private int renderPriority;
    public int RenderPriority { get =>renderPriority ; set =>renderPriority = value ; }
}
