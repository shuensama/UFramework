using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using ShuenFramework.UI.Transitions;

namespace ShuenFramework.UI.Core
{
    /// <summary>
    /// UIƽӿڣṩ�����UI����Ŀ��ƹ��ܣ���ʾ������
    /// </summary>
    public interface IUIControl  
    { 
        string UIId { get; set; }

        bool IsVisible { get; }

        void Show();

        void Show(IUIProperties properties);
        void Hide();

        event Action<IUIControl> ActionOnUIDestroyed;
        event Action<IUIControl> ActionOnUIHide;
    }

    /// <summary>
    /// ÿuiҪصĿűUIʾأȹ���
    /// </summary>
    /// <typeparam name="TUIProperties"></typeparam>
    public class UIController : MonoBehaviour, IUIControl, IUITransition 
    {
        [Header("UI Properties")]
        [Tooltip("UI")]
        [SerializeField]
        private IUIProperties properties;

        public IUIProperties Properties { get => properties; set => properties = value; }

        protected string uiId;
        public string UIId { get => uiId; set => uiId = value; }

        protected bool isVisible;
        public bool IsVisible => isVisible;

        public event Action<IUIControl> ActionOnUIDestroyed;
        public event Action<IUIControl> ActionOnUIHide;
        

        public Transform UITransform => transform;

        [Header("UI Transitions")]
        [Tooltip("ʾʱǷ񲥷Ŷ")]
        [SerializeField]
        protected bool shouldAnimate;

        [Tooltip("ʾĶ")]
        [SerializeField]
        protected UIAnimation inTransition;
        [Tooltip("صĶ")]
        [SerializeField]
        protected UIAnimation outTransition;

        public event Action<IUITransition> ActionOnInTransitionBegin;
        public event Action<IUITransition> ActionOnOutTransitionBegin;
        public event Action<IUITransition> ActionOnInTransitionFinished;
        public event Action<IUITransition> ActionOnOutTransitionFinished;

        protected virtual void Awake()
        {
            AddListeners();
        }

        protected virtual void OnDestroy()
        {
            ActionOnUIDestroyed?.Invoke(this);

            RemoveListeners();
            ActionOnInTransitionBegin = null;
            ActionOnOutTransitionBegin = null;
            ActionOnInTransitionFinished = null;
            ActionOnOutTransitionFinished = null;
            ActionOnUIHide = null;
            ActionOnUIDestroyed = null;
            
        }

        protected virtual void AddListeners()
        {

        }

        protected virtual void RemoveListeners()
        {
        }

        public void Show(IUIProperties properties)
        {
            Show<IUIProperties>(properties);
        }
        public void Show<TUIProperties>(TUIProperties properties) where TUIProperties : IUIProperties
        {  
            if(properties!=null)
            {
                SetProperties(properties);
                OnPropertiesSet();
            }

            Show();
        }
        protected virtual void SetProperties<TUIProperties>(TUIProperties properties) where TUIProperties : IUIProperties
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
            //UIʱ⣺
            //ʾUIڶǰӦüUIǰܿUIǵ͸
            //UIӦڶʧUI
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
            //ص붯,Ϊ첽Ҫȴɲܵ
            //ܻͬ⣺ûȡŶisVisibleûбȷ
            //Ҫ֤ŶȡȻܹûص֤ͬ
            inTransition.Animate(transform, OnTransitionInFinished);
        }
        public void ActivateUI()
        {
            gameObject.SetActive(true);
        }
        public bool ShouldAnimateWhenShowing()
        {
            return !IsVisible && shouldAnimate && inTransition != null;
        }
        protected virtual void OnTransitionInBegin()
        {
            ActionOnInTransitionBegin?.Invoke(this);
        }
        protected virtual void OnTransitionInFinished()
        {
            isVisible = true;
            ActionOnInTransitionFinished?.Invoke(this);
        }
        protected virtual void OnTransitionOutBegin()
        {
            ActionOnOutTransitionBegin?.Invoke(this);
        }
        protected virtual void OnTransitionOutFinished()
        {
            //UIӦڶʧUI
            DeactivateUI();
            isVisible = false;
            ActionOnOutTransitionFinished?.Invoke(this);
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
            return isVisible && shouldAnimate && outTransition != null;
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
}