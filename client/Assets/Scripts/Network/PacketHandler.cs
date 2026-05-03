using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

internal class PacketHandler
{
    private delegate void Packet_(Packet packet);
    private static readonly Dictionary<PacketSC, Packet_> packetMap = new Dictionary<PacketSC, Packet_>()
    {
        { PacketSC.ACCEPT_LOGIN, RecvAcceptLogin },
        { PacketSC.SHOW_DIALOG, RecvShowDialog },
        { PacketSC.UPDATE_ORDER, RecvUpdateOrder },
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
    internal static void SendLogin(string username, string password)
    {
        Packet packet = new Packet((int)PacketCS.LOGIN);

        packet.WriteString(username);
        packet.WriteString(password);

        WebSocketClient.Send(packet.ToArray());
    }
    internal static void SendAddOrder(int userId, int menuId)
    {
        Packet packet = new Packet((int)PacketCS.ADD_ORDER);

        packet.WriteInt(userId);
        packet.WriteInt(menuId);

        WebSocketClient.Send(packet.ToArray());
    }
    #endregion


    #region Receive
    private static void RecvAcceptLogin(Packet packet)
    {
        int id = packet.ReadInt();
        string username = packet.ReadString();
        UserData data = new UserData(id, username);

        EventManager.CallOnAcceptLogin(data);
    }
    private static void RecvShowDialog(Packet packet)
    {
        string message = packet.ReadString();

        UIDialog.Show(message);
    }
    private static void RecvUpdateOrder(Packet packet)
    {
        EventManager.CallOnUpdateOrder();
    }
    #endregion
}