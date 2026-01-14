using UnityEngine;
using UnityEngine.UIElements;

public sealed class Tester : MonoBehaviour
{
    Label _displayLabel;
    TextField _inputField;
    string _prevComposition;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        _displayLabel = root.Q<Label>("display-label");
        _inputField = root.Q<TextField>("input-field");
        _inputField.RegisterValueChangedCallback(OnTextFieldValueChanged);
        _inputField.RegisterCallback<KeyDownEvent>(OnInputFieldKeyDown, TrickleDown.TrickleDown);
    }

    void OnTextFieldValueChanged(ChangeEvent<string> evt)
      => _prevComposition = Input.compositionString;

    void OnInputFieldKeyDown(KeyDownEvent evt)
    {
        if (Input.compositionString.Length > 0 || _prevComposition.Length > 0) return;
        if (evt.keyCode != KeyCode.Return && evt.keyCode != KeyCode.KeypadEnter) return;
        _displayLabel.text = _inputField.value;
    }
}
