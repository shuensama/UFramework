using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public interface IUITransition
{
    UIAnimation InTransition { get; }
    UIAnimation OutTransition { get; }

    void TransitionOut();
    void TransitionIn();

    Action<IUITransition> ActionOnInTransitionBegin { get; set; }
    Action<IUITransition> ActionOnOutTransitionBegin { get; set; }
    Action<IUITransition> ActionOnInTransitionFinished { get; set; }
    Action<IUITransition> ActionOnOutTransitionFinished { get; set; }

}

public abstract class UIAnimation : MonoBehaviour
{
    protected  bool isAnimationFinished = true;
    public bool IsAnimationFinished => isAnimationFinished;
    public abstract void Animate(Transform target, Action actionOnFinished);
}