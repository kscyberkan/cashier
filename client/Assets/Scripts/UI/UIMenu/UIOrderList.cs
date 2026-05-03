using Database.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIOrderList : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private GameObject _orderObjectPrefab;
    [SerializeField] private Button _closeButton;
    [SerializeField] private TMP_Text _differenceText;

    private static class OrderListData
    {
        internal static API.Customer.OrderResponse data;
    }
    protected void Awake()
    {
        _closeButton.onClick.AddListener(OnClickCloseButton);
    }

    private async Task UpdateDifferenceText()
    {
        API.APIResponse<double> res = await API.Customer.GetUserPayDifference(ProgramController.userData.id);
        if (res != null)
        {
            if (res.success)
            {
                _differenceText.text = $"ค้างชำระ : {res.data:N2} ฿";
            }
            else if (res.error != null)
            {
                UIDialog.Show(res.error.message);
            }
        }
    }

    protected void OnEnable()
    {
        foreach (Transform t in _content)
        {
            Destroy(t.gameObject);
        }

        _ = UpdateDifferenceText();
        _ = UpdateOrderList();
    }

    private async Task UpdateOrderList()
    {
        API.APIResponse<API.Customer.OrderResponse> res = await API.Customer.GetOrder(ProgramController.userData.id);

        Debug.Log(JsonConvert.SerializeObject(res));
        if (res != null)
        {
            if (res.success)
            {
                OrderListData.data = res.data;

                CreateOrder(res.data.items);
            }
            else if (res.error != null)
            {
                UIDialog.Show(res.error.message);
            }
        }
    }

    public void CreateOrder(List<Order> orders)
    {
        foreach (Transform t in _content)
        {
            Destroy(t.gameObject);
        }

        foreach (Order order in orders)
        {
            GameObject obj = Instantiate(_orderObjectPrefab, _content);
            if (obj.TryGetComponent(out OrderObject oo))
            {
                oo.Setup(order);
            }
        }
    }

    public void OnClickCloseButton()
    {
        gameObject.SetActive(false);
    }
}
