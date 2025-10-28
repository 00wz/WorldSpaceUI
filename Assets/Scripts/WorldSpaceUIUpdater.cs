using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Manages and updates world space UI elements in the scene.
/// </summary>
public class WorldSpaceUIUpdater : MonoBehaviour
{
    private float _cameraFovCtg;
    private List<WorldSpaceVisualElement> _worldSpaceVisualElements = new List<WorldSpaceVisualElement>();
    private Camera TargetCamera;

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
        TargetCamera = Camera.main;
        _cameraFovCtg = 1f/Mathf.Tan(TargetCamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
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

            float scale = (Screen.height * el.WorldHeight * _cameraFovCtg / screenPos.z) / el.layout.height;

            el.style.position = Position.Absolute;
            /*
                        float width = ResolveDimension(el, true);
                        float height = ResolveDimension(el, false);

                        if (width <= 0f || height <= 0f)
                        {
                            Rect bounds = el.worldBound;
                            if (width <= 0f)
                            {
                                width = bounds.width;
                            }

                            if (height <= 0f)
                            {
                                height = bounds.height;
                            }
                        }*/
            float width = el.layout.width;
            float height = el.layout.height;
            var pivotX = 0.5f;
            var pivotY = 0.5f;
            float halfWidth = width * pivotX - width * (scale - 1f) * (0.5f - pivotX);
            float halfHeight = height * pivotY - height * (scale - 1f) * (0.5f - pivotY);

            // Позиционируем элемент относительно центра
            el.style.left = screenPos.x - halfWidth;
            el.style.top = Screen.height - screenPos.y - halfHeight; // UI Toolkit: (0,0) — верхний левый угол

            el.style.transformOrigin = new StyleTransformOrigin(new TransformOrigin(
                new Length(50f, LengthUnit.Percent),
                new Length(50f, LengthUnit.Percent),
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
        if (element == null)
        {
            return 0f;
        }

        float value = horizontal ? element.resolvedStyle.width : element.resolvedStyle.height;
        if (!float.IsNaN(value) && value > 0f)
        {
            return value;
        }

        Rect layout = element.layout;
        value = horizontal ? layout.width : layout.height;
        if (value > 0f)
        {
            return value;
        }

        Rect bounds = element.worldBound;
        value = horizontal ? bounds.width : bounds.height;
        if (value > 0f)
        {
            return value;
        }

        for (int i = 0; i < element.hierarchy.childCount; i++)
        {
            VisualElement child = element.hierarchy[i];
            float childValue = ResolveDimension(child, horizontal);
            if (childValue > 0f)
            {
                return childValue;
            }
        }

        return 0f;
    }
}
