using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ShuenFramework.UI.Core
{
    public interface IUITransition
    {
        void TransitionOut();
        void TransitionIn();

        event Action<IUITransition> ActionOnInTransitionBegin;
        event Action<IUITransition> ActionOnOutTransitionBegin;
        event Action<IUITransition> ActionOnInTransitionFinished;
        event Action<IUITransition> ActionOnOutTransitionFinished;
    }

    public abstract class UIAnimation : MonoBehaviour
    {
        protected  bool isAnimationFinished = true;
        public bool IsAnimationFinished => isAnimationFinished;
        public abstract void Animate(Transform target, Action actionOnFinished);
    }
}