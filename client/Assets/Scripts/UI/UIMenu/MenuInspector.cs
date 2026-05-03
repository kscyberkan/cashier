using Database.Model;
using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuInspector : MonoBehaviour
{    
    [SerializeField] private Image _image;
    [SerializeField] private Button _allButton;
    [SerializeField] private Button _orderButton;

    [SerializeField] private UIOrderList _uiOrderList;

    private MenuItem _data;

    protected void Awake()
    {
        _allButton.onClick.AddListener(OnClickShowOrderList);
        _orderButton.onClick.AddListener(OnClickOrder);
    }

    public void Setup(MenuItem data)
    {
        _data = data;

        _image.sprite = data.image.Base64ToSprite();
    }

    private void OnClickOrder()
    {
        if (_data == null)
        {
            UIDialog.Show("โปรดเลือกเมนูก่อน");
            return;
        }

        UIConfirmDialog.Show($"สั่ง \"{_data.name}\"", OnConfirmOrder);
    }

    private void OnConfirmOrder()
    {
        PacketHandler.SendAddOrder(ProgramController.userData.id, _data.id);
    }

    private void OnClickShowOrderList()
    {
        _uiOrderList.gameObject.SetActive(true);
    }
}
