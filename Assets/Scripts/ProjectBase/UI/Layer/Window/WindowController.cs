using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class WindowController : UIController<WindowProperties> 
{
    protected override void SetProperties(WindowProperties properties)
    {
        if(properties != null && properties.WouldSuppressPrefabProperties) 
            Properties = properties;
    }
}
