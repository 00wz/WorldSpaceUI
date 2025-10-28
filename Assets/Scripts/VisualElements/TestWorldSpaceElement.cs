using UnityEngine;
using UnityEngine.UIElements;

public class TestWorldSpaceElement : WorldSpaceVisualElement
{
    public TestWorldSpaceElement(Transform target, WorldSpaceUIUpdater worldSpaceUIUpdater) : base(target, worldSpaceUIUpdater)
    {
        Resources.Load<VisualTreeAsset>("TestWorldSpaceElement").CloneTree(this);

        // Найти элемент pivot
        var pivotElement = this.Q<VisualElement>("pivot");
        if (pivotElement != null)
        {
            // Подписка на событие изменения геометрии
            EventCallback<GeometryChangedEvent> onGeometryChanged = null;
            onGeometryChanged = (evt) =>
            {
                var rootWidth = this.resolvedStyle.width;
                var rootHeight = this.resolvedStyle.height;
                var pivotLeft = pivotElement.resolvedStyle.left;
                var pivotTop = pivotElement.resolvedStyle.top;

                float x = rootWidth > 0 ? pivotLeft / rootWidth : 0f;
                float y = rootHeight > 0 ? pivotTop / rootHeight : 0f;

                this.Pivot = new Vector2(x, y);

                // Отписаться после первого срабатывания
                this.UnregisterCallback<GeometryChangedEvent>(onGeometryChanged);
            };
            this.RegisterCallback<GeometryChangedEvent>(onGeometryChanged);
        }
    }
}
