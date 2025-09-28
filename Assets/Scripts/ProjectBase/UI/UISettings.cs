using System;
using System.Collections;
using System.Collections.Generic;
using ShuenFramework.UI.Core;
using UnityEngine;
using UnityEngine.Device;

namespace ShuenFramework.UI
{
    [Serializable]
    public class UILayerMapping
    {
        public string layerName;
        public UILayer layerPrefab;
        public List<GameObject> uiPrefabs;
    }

    [CreateAssetMenu(fileName = "UISettings", menuName = "UI/UI Settings")]
    public class UISettings : ScriptableObject
    {
        [Tooltip("Layer and UI prefab mappings")]
        [SerializeField] private List<UILayerMapping> layerMappings;
        public List<UILayerMapping> LayerMappings => layerMappings;

        [Tooltip("Deactivate UIs on start")]
        [SerializeField] private bool shouldDeactivateUI = true;
        public bool ShouldDeactivateUI => shouldDeactivateUI;

        [Tooltip("Instantiate UIs on start")]
        [SerializeField] private bool shouldInstantiateUI = true;
        public bool ShouldInstantiateUI => shouldInstantiateUI;


        private void OnValidate()
        {
            if (layerMappings == null) return;
            
            foreach (var mapping in layerMappings)
            {
                if (mapping.uiPrefabs == null) continue;
                
                mapping.uiPrefabs.RemoveAll(uiPrefab =>
                {
                    if (uiPrefab != null && uiPrefab.GetComponent<IUIControl>() == null)
                    {
                        Debug.LogError($"[UISettings] Removed '{uiPrefab.name}' from '{mapping.layerName}' as it has no UIController attached!");
                        return true;
                    }
                    return false;
                });
            }
        }
    }
}
