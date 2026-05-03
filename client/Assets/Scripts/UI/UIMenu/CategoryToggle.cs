using Database.Model;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CategoryToggle : MonoBehaviour
{
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private Toggle _toggle;

    private MenuItemCategory data;

    protected void Awake()
    {
        _toggle.onValueChanged.AddListener(OnValueChange);
    }

    public void Setup(MenuItemCategory menuItemCategory, ToggleGroup group = null)
    {
        data = menuItemCategory;

        _nameText.text = data.name;
        _toggle.group = group;
    }

    private void OnValueChange(bool isOn)
    {
        if (isOn)
        {
            UIMenu.current.SelectMenuCategory(data);
        }
    }
}
