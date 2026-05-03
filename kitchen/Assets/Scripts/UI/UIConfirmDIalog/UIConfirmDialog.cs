using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIConfirmDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Button _cancelButton;
    [SerializeField] private Button _confirmButton;

    private Action _onConfirm;
    private Action _onCancel;

    protected void Awake()
    {
        _cancelButton.onClick.AddListener(OnClickCancel);
        _confirmButton.onClick.AddListener(OnClickConfirm);
    }

    public static void Show(string msg, Action onConfrim, Action onCancel = null)
    {
        GameObject obj = Instantiate(Resources.Load<GameObject>("UI/UIConfirmDialog"));
        obj.GetComponent<UIConfirmDialog>().Setup(msg, onConfrim, onCancel);
        DontDestroyOnLoad(obj);
    }

    public void Setup(string msg, Action onConfrim, Action onCancel = null)
    {
        _onConfirm = onConfrim;
        _onCancel = onCancel;

        _messageText.text = msg;
    }

    public void OnClickCancel()
    {
        Destroy(gameObject);
        _onCancel?.Invoke();
    }

    public void OnClickConfirm()
    {
        Destroy(gameObject);
        _onConfirm?.Invoke();
    }
}
