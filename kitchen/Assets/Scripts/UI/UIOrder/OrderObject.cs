using Database.Model;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderObject : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Button _selectButton;

    private Order _data;

    protected void Awake()
    {
        _selectButton.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        UIOrder.current.SelectOrder(_data);
    }

    public void Setup(Order order)
    {
        _data = order;

        MenuItem menuItem = UIOrder.MenuData.GetMenuItemById(order.menuId);
        _image.sprite = menuItem.image.Base64ToSprite();
        _nameText.text = menuItem.name;
    }
}
