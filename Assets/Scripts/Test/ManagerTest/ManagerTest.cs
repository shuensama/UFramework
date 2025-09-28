using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerTest : MonoBehaviour
{
    [SerializeField]
    private UISettings uiSettings;

    private UIManager uiManager;

    private void Awake()
    {
        uiManager = uiSettings.CreateUIInstance();
    }

    public void Start()
    {
        uiManager.ShowUIById<PanelLayer>("TestPanel");
        uiManager.ShowUIById<WindowLayer>("TestPopup");
    }
}
