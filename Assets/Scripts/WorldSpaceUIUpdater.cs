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

            float width = el.layout.width;
            float height = el.layout.height;
            float scale = (Screen.height * el.WorldHeight * _cameraFovCtg / screenPos.z) / height;

            el.style.position = Position.Absolute;

            var pivotX = el.style.transformOrigin.value.x.unit == LengthUnit.Percent ? el.style.transformOrigin.value.x.value / 100f : el.style.transformOrigin.value.x.value; 
            var pivotY = el.style.transformOrigin.value.y.unit == LengthUnit.Percent ? el.style.transformOrigin.value.y.value / 100f : el.style.transformOrigin.value.y.value;
            float halfWidth = width * pivotX - width * (scale - 1f) * (0.5f - pivotX);
            float halfHeight = height * pivotY - height * (scale - 1f) * (0.5f - pivotY);

            // Позиционируем элемент относительно центра
            el.style.left = screenPos.x - halfWidth;
            el.style.top = Screen.height - screenPos.y - halfHeight; // UI Toolkit: (0,0) — верхний левый угол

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
}
