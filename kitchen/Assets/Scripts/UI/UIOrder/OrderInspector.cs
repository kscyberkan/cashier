using Database.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderInspector : MonoBehaviour
{
    [SerializeField] private TMP_Text _detailText;
    [SerializeField] private Button _servedButton;
    [SerializeField] private Button _cancelButton;

    private Order _data;

    protected void Awake()
    {
        _servedButton.onClick.AddListener(OnClickServed);
        _cancelButton.onClick.AddListener(OnClickCancel);
    }

    private void OnClickCancel()
    {
        if (_data == null) return;
        UIConfirmDialog.Show("คุณต้องการยกเลิกรายการใช่ไหม?", OnConfirmCancel);
    }

    private void OnConfirmCancel()
    {
        PacketHandler.SendUpdateOrderStatus(_data.id, OrderStatus.cancel);
        Clear();
    }

    private void OnClickServed()
    {
        if (_data == null) return;
        UIConfirmDialog.Show("คุณเสิร์ฟรายการนี้แล้วใช่ไหม?", OnConfirmServed);
    }

    private void OnConfirmServed()
    {
        PacketHandler.SendUpdateOrderStatus(_data.id, OrderStatus.served);
        Clear();
    }

    private void Clear()
    {
        _data = null;
        _detailText.text = "รายละเอียด";
    }

    public void Setup(Order order)
    {
        _data = order;
        _detailText.text = UIOrder.MenuData.GetMenuItemById(order.menuId).detail;
    }



}
