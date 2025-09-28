using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelTest : MonoBehaviour
{
    public PanelLayer PanelLayer;
    public PanelController panelController;
    // Start is called before the first frame update
    void Start()
    {
        UIManager.Instance.RegisterUI<PanelLayer>("PanelTest",panelController);
        UIManager.Instance.ShowUIById<PanelLayer,PanelProperties>("PanelTest",null);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            UIManager.Instance.ShowUIById<PanelLayer, PanelProperties>("PanelTest", null);
        }
        
        if(Input.GetMouseButtonDown(1))
        {
            UIManager.Instance.HideUIById<PanelLayer>("PanelTest");
        }
    }
}
