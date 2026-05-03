internal static class EventManager
{
    internal delegate void OnUpdateOrderAction();
    internal static event OnUpdateOrderAction onUpdateOrder;
    internal static void CallOnUpdateOrder() => onUpdateOrder?.Invoke();

    internal delegate void OnAcceptKitchenConnectAction();
    internal static event OnAcceptKitchenConnectAction onAcceptKitchenConnect;
    internal static void CallAcceptKitchenConnect() => onAcceptKitchenConnect?.Invoke();
}