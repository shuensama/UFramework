using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Device;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

[CreateAssetMenu(fileName = "UISettings", menuName = "UI/UI Settings")]
public class UISettings : ScriptableObject
{
    [Tooltip("UI Manager的预制体")]
    [SerializeField] private UIManager templateUIManager = null;
    [Tooltip("界面的预制体")]
    [SerializeField] private List<GameObject> uisToRegister = null;
    [Tooltip("初始化后默认不激活界面")]
    [SerializeField] private bool ShouldDeactivateUI = true;
    [Tooltip("是否实例化界面")]
    [SerializeField] private bool ShouldInstantiateUI = true;

    public UIManager CreateUIInstance()
    {
        var uiManager = Instantiate(templateUIManager);
        if(ShouldInstantiateUI)
        {
            foreach(var ui in uisToRegister)
            {
                var uiInstance = Instantiate(ui);
                var uiController = uiInstance.GetComponent<IUIControl>();
                if(uiController != null)
                {
                    if (uiController as PanelController)
                        uiManager.RegisterUI<PanelLayer>(ui.name, uiController);
                    if (uiController as WindowController)
                        uiManager.RegisterUI<WindowLayer>(ui.name, uiController);

                    if (ShouldDeactivateUI && ui.activeSelf)
                        ui.SetActive(false);
                }
                else
                {
                    Debug.LogError("[UIConfig] UI doesn't contain a UIController! Skipping " + ui.name);
                }
            }
        }
        return uiManager;
    }

    private void OnValidate()
    {
        List<GameObject> uisToRemove = new List<GameObject>();
        for (int i = 0; i < uisToRegister.Count; i++)
        {
            var ui = uisToRegister[i].GetComponent<IUIControl>();
            if (ui == null)
            {
                uisToRemove.Add(uisToRemove[i]);
            }
        }

        if (uisToRemove.Count > 0)
        {
            Debug.LogError("[UISettings] Some UIs that were added to the UI Prefab List didn't have UIControllers attached to them! Removing.");
            foreach (var ui in uisToRemove)
            {
                Debug.LogError("[UISettings] Removed " + ui.name + " from " + name + " as it has no UIController attached!");
                uisToRegister.Remove(ui);
            }
        }
    }
}
