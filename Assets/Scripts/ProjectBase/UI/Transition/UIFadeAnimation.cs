using System;
using System.ComponentModel;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using ShuenFramework.UI.Core;

namespace ShuenFramework.UI.Transitions
{
    /// <summary>
    /// 붯ͬԸԼ���װDoTween��Ҳ��
    /// </summary>
    public class UIFadeAnimation : UIAnimation
    {
        [SerializeField] private float duration = 0.5f;
        [SerializeField] private bool isOut = false;

        private CanvasGroup canvasGroup;
        private float timer;
        private Action currentActionOnFinished;

        private float startValue;
        private float endValue;

        public override void Animate(Transform target, Action callWhenFinished)
        {
           if(IsAnimationCurrentlyPlaying())
            {
                //ϻǰ
                OnAnimationInterrupted();
                return;
            }
                

           Initialize(target, callWhenFinished);


        }
        private bool IsAnimationCurrentlyPlaying()
        {
            return !isAnimationFinished;
        }
        private void OnAnimationInterrupted()
        {
            OnAnimationFinished();
        }
        private void Initialize(Transform target, Action callWhenFinished)
        {
            
            if(canvasGroup ==null)
            {
                canvasGroup = target.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                {
                    canvasGroup = target.gameObject.AddComponent<CanvasGroup>();
                }
            }

            if (isOut)
            {
                startValue = 1f;
                endValue = 0f;
            }
            else
            {
                startValue = 0f;
                endValue = 1f;
            }

            currentActionOnFinished = callWhenFinished;
            timer = duration;
            canvasGroup.alpha = startValue;
            isAnimationFinished = false;
        }

        private void OnAnimationFinished()
        {
            currentActionOnFinished?.Invoke();
            canvasGroup.alpha = endValue;
            currentActionOnFinished = null;
            isAnimationFinished = true;
            
        }
        private void Update()
         {
             if (isAnimationFinished)
             {
                 return;
             }

             if (timer > 0f)
                DoAnimate();
             else
                OnAnimationFinished();

         }

        private void DoAnimate()
        {
            timer -= Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(endValue, startValue, timer / duration);
        }
    }
}