using System;
using System.Text;
using System.Net.WebSockets;
using System.Threading;
using UnityEngine;
using System.Threading.Tasks;

internal static class WebSocketClient
{
    private static ClientWebSocket socket;
    private static int BUFFER_SIZE = 1024 * 1024 * 5; // << 5 MB

    private static CancellationTokenSource cancellationTokenSource;

    internal static event Action<byte[]> OnReceiveMessage; // <<< เราสร้าง OnMessage event เอง
    internal static event Action OnDisconnected; // <<< event ตอนที่ disconnect

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void Init()
    {
        OnReceiveMessage += PacketHandler.HandleMassage;

        Application.quitting += () =>
        {
            if (socket != null)
            {
                Stop();
            }
        };
    }

    internal static async Task<bool> Connect()
    {
        if (socket != null && socket.State == WebSocketState.Open)
        {
            cancellationTokenSource.Cancel();
            socket = null;
        }

        socket = new ClientWebSocket();
        cancellationTokenSource = new CancellationTokenSource();
        Uri serverUri = new Uri(Config.SERVER_WEBSOCKET);

        try
        {
            await socket.ConnectAsync(serverUri, CancellationToken.None);

            // เริ่ม loop รับข้อความ
            _ = ReceiveLoop(); // <<< ไม่ต้องรอ ให้มันวิ่งเอง
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("Connection failed: " + ex.Message);
            return false;
        }
    }

    private static async Task ReceiveLoop()
    {
        try
        {
            while (socket.State == WebSocketState.Open)
            {
                byte[] buffer = new byte[BUFFER_SIZE];
                WebSocketReceiveResult result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationTokenSource.Token);

                if (result.MessageType == WebSocketMessageType.Binary)
                {
                    // เรียก event OnMessageReceived
                    OnReceiveMessage?.Invoke(buffer);
                }
                else if (result.MessageType == WebSocketMessageType.Close)
                {
                    Debug.Log("Server closed connection.");
                    await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                    OnDisconnected?.Invoke();
                    break;
                }
            }
        }
        catch
        {
            //Debug.LogError("Error in ReceiveLoop: " + ex.Message);
            OnDisconnected?.Invoke();
        }
    }

    internal static async void Send(byte[] data)
    {
        if (socket.State == WebSocketState.Open)
        {
            await socket.SendAsync(new ArraySegment<byte>(data), WebSocketMessageType.Binary, true, CancellationToken.None);
        }
    }

    private static void Stop()
    {
        cancellationTokenSource?.Cancel();
        socket?.Abort();
        socket?.Dispose();
    }
}
