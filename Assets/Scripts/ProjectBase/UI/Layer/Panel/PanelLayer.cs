using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelLayer : UILayer<PanelController>
{
    [SerializeField]
    private PanelPriorityMap priorityMap = null;



    protected sealed override void SetUIRenderPriority(PanelController ui)
    {
        ui.Properties.RenderPriority = priorityMap.LayerPriorityToRenderPriority(ui.Properties.PanelPriority);
    }
    public override int GetUIRenderPriority(IUITransform ui)
    {
        PanelController panel = ui as PanelController;
        return panel.Properties.RenderPriority;
    }

}
