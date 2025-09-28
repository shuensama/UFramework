using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using ShuenFramework.UI.Core;
using ShuenFramework.UI.Layers;
using UnityEngine;
using UnityEngine.UI;

namespace ShuenFramework.UI
{
    public class UIManager : MonoSingletonBase<UIManager>
    {
        [SerializeField] private UISettings settings;
        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        private readonly Dictionary<Type, ILayer> layers = new Dictionary<Type, ILayer>();
        private readonly Dictionary<string, ILayer> uiIdToLayerMap = new Dictionary<string, ILayer>();

        private void Initialize()
        {
            if (!settings.ShouldInstantiateUI) return;

            var uiRoot = transform;

            foreach (var mapping in settings.LayerMappings)
            {
                if (mapping.layerPrefab == null)
                {
                    Debug.LogError($"[UIManager] Layer prefab is null for layer '{mapping.layerName}'. Skipping.");
                    continue;
                }

                var layerInstance = Instantiate(mapping.layerPrefab, uiRoot);
                layerInstance.name = mapping.layerPrefab.name;
                
                var layerType = layerInstance.GetType();
                if (!layers.ContainsKey(layerType))
                {
                    layers.Add(layerType, layerInstance);
                }

                foreach (var uiPrefab in mapping.uiPrefabs)
                {
                    if (uiPrefab == null) continue;

                    var uiInstance = Instantiate(uiPrefab, layerInstance.transform);
                    var uiController = uiInstance.GetComponent<IUIControl>();

                    if (uiController != null)
                    {
                        var uiId = uiPrefab.name;
                        layerInstance.RegisterUI(uiId, uiController);
                        uiIdToLayerMap[uiId] = layerInstance;

                        if (settings.ShouldDeactivateUI && uiInstance.activeSelf)
                        {
                            uiInstance.SetActive(false);
                        }
                    }
                    else
                    {
                        Debug.LogError($"[UIManager] UI prefab '{uiPrefab.name}' does not have a UIController component. Skipping.");
                    }
                }
            }
        }

        public void ShowUIById(string uiId)
        {
            if (uiIdToLayerMap.TryGetValue(uiId, out var layer))
            {
                layer.ShowUIById(uiId);
            }
            else
            {
                Debug.LogError($"[UIManager] UI with id '{uiId}' is not registered to any layer.");
            }
        }

        public void ShowUIById<TUIProperties>(string uiId, TUIProperties properties) where TUIProperties : IUIProperties
        {
            if (uiIdToLayerMap.TryGetValue(uiId, out var layer))
            {
                layer.ShowUIById(uiId, properties);
            }
            else
            {
                Debug.LogError($"[UIManager] UI with id '{uiId}' is not registered to any layer.");
            }
        }

        public void HideUIById(string uiId)
        {
            if (uiIdToLayerMap.TryGetValue(uiId, out var layer))
            {
                layer.HideUIById(uiId);
            }
            else
            {
                Debug.LogError($"[UIManager] UI with id '{uiId}' is not registered to any layer.");
            }
        }

        public void HideAllUI()
        {
            foreach (var layer in layers.Values)
            {
                layer.HideAllUI();
            }
        }

        public T GetLayer<T>() where T : class, ILayer
        {
            if (layers.TryGetValue(typeof(T), out var layer))
            {
                return layer as T;
            }
            return null;
        }
    }
}
