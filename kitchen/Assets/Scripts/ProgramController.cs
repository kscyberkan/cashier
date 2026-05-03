using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ProgramController : MonoBehaviour
{
    public static ProgramController instance { get; private set; }

    public delegate void OnReconnectedAction();
    public static event OnReconnectedAction onReconnected;

    protected void Awake()
    {
        if (instance)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        Application.runInBackground = true;
        WebSocketClient.OnDisconnected += OnDisconnected;

        Init();
    }

    private void Init()
    {
        Connect();
    }

    private async void Connect()
    {
        if (!Application.isPlaying) return;

        if (await WebSocketClient.Connect())
        {
            PacketHandler.SendKitchenConnect();
            EventManager.onAcceptKitchenConnect += ConnectOnAcceptKitchenConnect;
        }
        else
        {
            Connect();
        }
    }

    private void ConnectOnAcceptKitchenConnect()
    {
        EventManager.onAcceptKitchenConnect -= ConnectOnAcceptKitchenConnect;
        SceneManager.LoadScene("Order");
    }

    private void OnDisconnected()
    {
        Reconnect();
    }

    private bool reconnecting = false;
    private async void Reconnect()
    {
        await new WaitForSeconds(1);

        if (!Application.isPlaying || reconnecting) return;

        reconnecting = true;

        if (await WebSocketClient.Connect())
        {
            EventManager.onAcceptKitchenConnect += ReconnectOnAcceptKitchenConnect;
            PacketHandler.SendKitchenConnect();
        }
        else
        {
            Reconnect();
        }

        reconnecting = false;
    }

    private void ReconnectOnAcceptKitchenConnect()
    {
        EventManager.onAcceptKitchenConnect -= ReconnectOnAcceptKitchenConnect;
        onReconnected?.Invoke();
    }

    protected void OnDestroy()
    {
        WebSocketClient.OnDisconnected -= OnDisconnected;
    }
}
