using UnityEngine;
using UnityEngine.UIElements;

public class TestWorldSpaceElement : WorldSpaceVisualElement
{
    private Label _label;
    private Label _content;
    public TestWorldSpaceElement(Transform target, WorldSpaceUIUpdater worldSpaceUIUpdater) : base(target, worldSpaceUIUpdater)
    {
        Resources.Load<VisualTreeAsset>("TestWorldSpaceElement").CloneTree(this);

        _label = this.Q<Label>("label");
        _content = this.Q<Label>("content");

        CalculatePivot();
    }

    public void SetLabel(string value)
    {
        _label.text = value;
    }
    
    public void SetContent(string value)
    {
        _content.text = value;
    }

    private void CalculatePivot()
    {
        var pivotElement = this.Q<VisualElement>("pivot");
        if (pivotElement != null)
        {
            this.RegisterCallbackOnce<GeometryChangedEvent>((evt) =>
            {
                var rootWidth = this.resolvedStyle.width;
                var rootHeight = this.resolvedStyle.height;
                var pivotLeft = pivotElement.resolvedStyle.left;
                var pivotTop = pivotElement.resolvedStyle.top;

                float x = rootWidth > 0 ? pivotLeft / rootWidth : 0f;
                float y = rootHeight > 0 ? pivotTop / rootHeight : 0f;

                this.Pivot = new Vector2(x, y);
            });
        }
    }
}
