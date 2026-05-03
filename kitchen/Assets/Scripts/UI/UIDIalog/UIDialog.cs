using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIDialog : MonoBehaviour
{
    [SerializeField] private TMP_Text _messageText;
    [SerializeField] private Button _closeButton;

    protected void Awake()
    {
        _closeButton.onClick.AddListener(OnClickClose);
    }

    public static void Show(string msg)
    {
        GameObject obj = Instantiate(Resources.Load<GameObject>("UI/UIDialog"));
        obj.GetComponent<UIDialog>().Setup(msg);
        DontDestroyOnLoad(obj);
    }

    public void Setup(string msg)
    {
        _messageText.text = msg;
    }

    public void OnClickClose()
    {
        Destroy(gameObject);
    }
}
