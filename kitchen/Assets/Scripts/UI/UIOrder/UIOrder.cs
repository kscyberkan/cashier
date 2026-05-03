using Database.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class UIOrder : MonoBehaviour
{
    [SerializeField] private Transform _orderContent;
    [SerializeField] private GameObject _orderObjectPrefab;

    [SerializeField] private OrderInspector _orderInspector;

    public static class MenuData
    {
        public static List<MenuItem> data = new List<MenuItem>();

        public static MenuItem GetMenuItemById(int id)
        {
            return data.SingleOrDefault(item => item.id == id);
        }
    }

    public static UIOrder current { get; private set; }
    //private static class OrderData
    //{

    //    public static int? currentPage = 0;
    //    public static int? rowPerPage = 0;
    //    public static int? maxPage = 1;
    //}

    protected async void Awake()
    {
        current = this;
        EventManager.onUpdateOrder += OnUpdateOrder;

        await Init();
    }

    private async Task Init()
    {
        await GetAllMenu();
        await RefreshOrderList();
    }

    private void OnUpdateOrder()
    {
        _ = RefreshOrderList();
    }

    public void SelectOrder(Order order)
    {
        _orderInspector.Setup(order);
    }

    private async Task GetAllMenu()
    {
        API.APIResponse<API.Customer.MenuItemResponse> res = await API.Customer.GetMenu();

        if (res != null)
        {
            if (res.success)
            {
                MenuData.data = res.data.items;
            }
            else
            {
                UIDialog.Show(res.error.message);
            }
        }
    }

    public async Task RefreshOrderList()
    {
        API.APIResponse<API.Kitchen.OrderResponse> res = await API.Kitchen.GetOrder(status: OrderStatus.pending);

        if (res != null)
        {
            if (res.success)
            {
                //OrderData.currentPage = res.data.currentPage;
                //OrderData.rowPerPage = res.data.rowPerPage;
                //OrderData.maxPage = res.data.maxPage;

                foreach (Transform t in _orderContent)
                {
                    Destroy(t.gameObject);
                }

                foreach (Order order in res.data.items)
                {
                    GameObject obj = Instantiate(_orderObjectPrefab, _orderContent);
                    if (obj.TryGetComponent(out OrderObject oo))
                    {
                        oo.Setup(order);
                    }
                }
            }
            else
            {
                UIDialog.Show(res.error.message);
            }
        }

        await new WaitForEndOfFrame();
        LayoutRebuilder.ForceRebuildLayoutImmediate(_orderContent.GetComponent<RectTransform>());
    }

    protected void OnDestroy()
    {
        EventManager.onUpdateOrder -= OnUpdateOrder;
    }
}
