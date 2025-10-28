using UnityEngine;
using UnityEngine.UIElements;

public class TestWorldSpaceElement : WorldSpaceVisualElement
{
    public TestWorldSpaceElement(Transform target, WorldSpaceUIUpdater worldSpaceUIUpdater) : base(target, worldSpaceUIUpdater)
    {
        Resources.Load<VisualTreeAsset>("TestWorldSpaceElement").CloneTree(this);
    }
}
