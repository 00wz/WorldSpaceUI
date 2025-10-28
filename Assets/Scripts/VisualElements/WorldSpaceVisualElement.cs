using UnityEngine;
using UnityEngine.UIElements;

public class WorldSpaceVisualElement : VisualElement
{
    private WorldSpaceUIUpdater _worldSpaceUIUpdater;
    public Transform Target { get; set; }
    public WorldSpaceVisualElement(Transform target, WorldSpaceUIUpdater worldSpaceUIUpdater)
    {
        Target = target;
        _worldSpaceUIUpdater = worldSpaceUIUpdater;
        this.RegisterCallback<AttachToPanelEvent>(evt => { worldSpaceUIUpdater.Register(this); });
        this.RegisterCallback<DetachFromPanelEvent>(evt => { worldSpaceUIUpdater.Unregister(this); });
    }
}
