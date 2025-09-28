using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowTest : MonoBehaviour
{
    [SerializeField]
    WindowController testWindow;
    [SerializeField]
    PopupWindowController testPopupWindow;
    // Start is called before the first frame update
    void Start()
    {
        UIManager.Instance.RegisterUI<WindowLayer>("testWindow",testWindow);
        UIManager.Instance.RegisterUI<WindowLayer>("testPopupWindow", testPopupWindow);

        UIManager.Instance.ShowUIById<WindowLayer>("testPopupWindow");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SureButton()
    {
        UIManager.Instance.HideUIById<WindowLayer>("testPopupWindow");
        UIManager.Instance.ShowUIById<WindowLayer>("testWindow");
    }
   

}

