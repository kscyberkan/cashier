internal static class EventManager
{
    internal delegate void OnAcceptLoginAction(UserData data);
    internal static event OnAcceptLoginAction onAcceptLogin;
    internal static void CallOnAcceptLogin(UserData data) => onAcceptLogin?.Invoke(data);

    internal delegate void OnUpdateOrderAction();
    internal static event OnUpdateOrderAction onUpdateOrder;
    internal static void CallOnUpdateOrder() => onUpdateOrder?.Invoke();
}