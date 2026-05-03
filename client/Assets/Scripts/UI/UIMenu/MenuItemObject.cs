using Database.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuItemObject : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private TMP_Text _priceText;
    [SerializeField] private Button _button;

    private MenuItem _data;

    protected void Awake()
    {
        _button.onClick.AddListener(OnClick);
    }

    public void Setup(MenuItem data)
    {
        _data = data;

        _image.sprite = data.image.Base64ToSprite();
        _nameText.text = data.name;
        _priceText.text = $"{data.price.ToString("N2")} ฿";
    }

    public void OnClick()
    {
        UIMenu.current.SelectMenu(_data);
    }
}
