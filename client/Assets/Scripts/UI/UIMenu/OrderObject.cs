using Database.Model;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderObject : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TMP_Text _nameText;

    private Order _data;

    public void Setup(Order order)
    {
        _data = order;

        MenuItem item = UIMenu.MenuData.GetMenuItemById(order.menuId);
        _image.sprite = item.image.Base64ToSprite();
        _nameText.text = item.name;
    }
}
