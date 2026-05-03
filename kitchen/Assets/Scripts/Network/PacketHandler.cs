using Database.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

internal class PacketHandler
{
    private delegate void Packet_(Packet packet);
    private static readonly Dictionary<PacketSC, Packet_> packetMap = new Dictionary<PacketSC, Packet_>()
    {
        { PacketSC.SHOW_DIALOG, RecvShowDialog },
        { PacketSC.UPDATE_ORDER, RecvUpdateOrder },
        { PacketSC.ACCEPT_KITCHEN_CONNECT, RecvAcceptKitchenConnect },
    };

    internal static void HandleMassage(byte[] data)
    {
        Packet packet = new Packet(data);

        try
        {
            if (packetMap.ContainsKey((PacketSC)packet.GetPacketID()))
            {
                packetMap[(PacketSC)packet.GetPacketID()](packet);
            }
            else
            {
                Debug.LogError($"Invalid packet id : {packet.GetPacketID()}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Packet id : {packet.GetPacketID()}, Error : {e.Message}\nStackTrace : {e.StackTrace}");
        }
    }

    #region Send
    internal static void SendKitchenConnect()
    {
        Packet packet = new Packet((int)PacketCS.KITCHEN_CONNECT);

        WebSocketClient.Send(packet.ToArray());
    }
    internal static void SendUpdateOrderStatus(int orderId, OrderStatus status)
    {
        Packet packet = new Packet((int)PacketCS.UPDATE_ORDER_STATUS);
        packet.WriteInt(orderId);
        packet.WriteString(status.ToString());

        WebSocketClient.Send(packet.ToArray());
    }
    #endregion


    #region Receive
    private static void RecvShowDialog(Packet packet)
    {
        string message = packet.ReadString();

        UIDialog.Show(message);
    }
    private static void RecvUpdateOrder(Packet packet)
    {
        EventManager.CallOnUpdateOrder();
    }
    private static void RecvAcceptKitchenConnect(Packet packet)
    {
        EventManager.CallAcceptKitchenConnect();
    }

    #endregion
}