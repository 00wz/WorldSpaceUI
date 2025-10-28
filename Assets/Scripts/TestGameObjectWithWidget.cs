using UnityEngine;
using UnityEngine.UIElements;

public class TestGameObjectWithWidget : MonoBehaviour
{
    private WorldSpaceUIUpdater _worldSpaceUIUpdater;
    private UIDocument _uiDocument;

    void Awake()
    {
        _worldSpaceUIUpdater = FindAnyObjectByType<WorldSpaceUIUpdater>();
        _uiDocument = FindAnyObjectByType<UIDocument>();
        var root = _uiDocument.rootVisualElement;
        root.Add(new TestWorldSpaceElement(this.transform, _worldSpaceUIUpdater));
    }
}
