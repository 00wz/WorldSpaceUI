using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using System.Linq;

/// <summary>
/// Manages and updates world space UI elements in the scene.
/// </summary>
public class WorldSpaceUIUpdater : MonoBehaviour
{
    private List<WorldSpaceVisualElement> _worldSpaceVisualElements = new List<WorldSpaceVisualElement>();
    public Camera TargetCamera;

    // Параметры масштабирования
    public float MinScale = 0.5f;
    public float MaxScale = 1.5f;
    public float MinDistance = 1f;
    public float MaxDistance = 50f;

    public void Register(WorldSpaceVisualElement element)
    {
        _worldSpaceVisualElements.Add(element);
    }

    public void Unregister(WorldSpaceVisualElement element)
    {
        _worldSpaceVisualElements.Remove(element);
    }

    void Awake()
    {
        if (TargetCamera == null)
        {
            TargetCamera = Camera.main;
        }
    }

    void Update()
    {
        if (TargetCamera == null || _worldSpaceVisualElements.Count == 0)
            return;

        // Кэшируем массив для производительности
        var elements = _worldSpaceVisualElements;
        int count = elements.Count;

        // Для сортировки по глубине
        var depthList = new List<(WorldSpaceVisualElement element, float depth, Vector3 screenPos)>(count);

        for (int i = 0; i < count; i++)
        {
            var el = elements[i];
            if (el.Target == null)
                continue;

            Vector3 worldPos = el.Target.position;
            Vector3 screenPos = TargetCamera.WorldToScreenPoint(worldPos);

            // Проверяем, находится ли объект перед камерой
            if (screenPos.z < 0)
            {
                el.style.display = DisplayStyle.None;
                continue;
            }
            else
            {
                el.style.display = DisplayStyle.Flex;
            }

            el.style.position = Position.Absolute;

            float width = ResolveDimension(el, true);
            float height = ResolveDimension(el, false);

            float halfWidth = width * 0.5f;
            float halfHeight = height * 0.5f;

            // Позиционируем элемент относительно центра
            el.style.left = screenPos.x - halfWidth;
            el.style.top = Screen.height - screenPos.y - halfHeight; // UI Toolkit: (0,0) — верхний левый угол

            // Масштаб по глубине
            float t = Mathf.InverseLerp(MinDistance, MaxDistance, screenPos.z);
            float scale = Mathf.Lerp(MaxScale, MinScale, t);

            el.style.transformOrigin = new StyleTransformOrigin(new TransformOrigin(
                Length.Percent(50f),
                Length.Percent(50f),
                0f));
            el.style.scale = new Scale(new Vector3(scale, scale, 1f));

            depthList.Add((el, screenPos.z, screenPos));
        }

        // Сортировка по глубине (ближе — выше)
        depthList.Sort((a, b) => a.depth.CompareTo(b.depth));

        // Устанавливаем порядок отрисовки (чем ближе, тем выше в иерархии)
        for (int i = 0; i < depthList.Count; i++)
        {
            var el = depthList[i].element;
            el.BringToFront();
        }
    }

    private static float ResolveDimension(VisualElement element, bool horizontal)
    {
        float value = horizontal ? element.resolvedStyle.width : element.resolvedStyle.height;
        if (float.IsNaN(value) || Mathf.Approximately(value, 0f))
        {
            Rect layout = element.layout;
            value = horizontal ? layout.width : layout.height;
        }

        if ((float.IsNaN(value) || Mathf.Approximately(value, 0f)) && element.hierarchy.childCount > 0)
        {
            var child = element.hierarchy[0];
            if (child != null && !ReferenceEquals(child, element))
            {
                value = ResolveDimension(child, horizontal);
            }
        }

        return float.IsNaN(value) ? 0f : value;
    }
}
