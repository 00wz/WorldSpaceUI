using UnityEngine;
using UnityEngine.UIElements;

public class WorldSpaceVisualElement : VisualElement
{
    private WorldSpaceUIUpdater _worldSpaceUIUpdater;
    public Transform Target { get; set; }
    public float WorldHeight { get; set; }
    public Vector2 Pivot{ get; protected set; }
    public WorldSpaceVisualElement(Transform target, WorldSpaceUIUpdater worldSpaceUIUpdater, float worldHeight = 1f)
    {
        Target = target;
        WorldHeight = worldHeight;
        _worldSpaceUIUpdater = worldSpaceUIUpdater;
        this.RegisterCallback<AttachToPanelEvent>(evt => { worldSpaceUIUpdater.Register(this); });
        this.RegisterCallback<DetachFromPanelEvent>(evt => { worldSpaceUIUpdater.Unregister(this); });
    }
}
