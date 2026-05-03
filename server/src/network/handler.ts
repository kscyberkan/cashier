import Packet from "@network/packet";
import { PacketCS, PacketSC } from "./packetList";
import cc from "@/utils/command_color";
import WebSocket from 'ws';
import { addOrder, kitchenConnect, login, updateOrderStatus } from "../main";
import type { UserData } from "@/prisma/user";
import type { OrderStatus } from "@/prisma/client";

type Packet_ = (socket: WebSocket, packet: Packet) => void;
const functionMaper: Map<number, Packet_> = new Map<number, Packet_>([
    [PacketCS.LOGIN, RecvLogin],
    [PacketCS.ADD_ORDER, RecvAddOrder],

    [PacketCS.KITCHEN_CONNECT, RecvKitchenConnect],
    [PacketCS.UPDATE_ORDER_STATUS, RecvUpdateOrderStatus],
]);

const packetQueue: (() => void)[] = [];

let isProcessing = false;
function processQueue() {
    if (isProcessing) return;
    isProcessing = true;

    while (packetQueue.length > 0) {
        const packet = packetQueue.shift();
        if (packet) {
            packet();
        }
    }

    isProcessing = false;
}

function hanlder(socket: WebSocket, packet: Packet) {
    try {
        const func: Packet_ | undefined = functionMaper.get(packet.getPacketID());
        if (func) {
            packetQueue.push(() => func(socket, packet));
            processQueue();
        }
        else {
            console.log(cc.Red(`Invalid packet id ${packet.getPacketID()}`))
        }
    }
    catch (e) {
        console.log(cc.Red(`Error : ${e}`))
    }
}

//#region Send
export function SendAcceptLogin(socket: WebSocket, user: UserData) {
    const packet = new Packet(PacketSC.ACCEPT_LOGIN);
    packet.writeInt(user.id);
    packet.writeString(user.username);
    packet.writeString(user.token);

    socket.send(packet.toBuffer())
}
export function SendShowDialog(socket: WebSocket, message: string) {
    const packet = new Packet(PacketSC.SHOW_DIALOG);
    packet.writeString(message);

    socket.send(packet.toBuffer())
}
export function SendUpdateOrder(socket: WebSocket) {
    const packet = new Packet(PacketSC.UPDATE_ORDER);

    socket.send(packet.toBuffer())
}


export function SendAcceptKitchenConnect(socket: WebSocket) {
    const packet = new Packet(PacketSC.ACCEPT_KITCHEN_CONNECT);
    socket.send(packet.toBuffer())
}
//#endregion

//#region Recv
function RecvLogin(socket: WebSocket, packet: Packet) {
    const username = packet.readString();
    const password = packet.readString();

    login(socket, username, password);
}
function RecvAddOrder(socket: WebSocket, packet: Packet) {
    const userId = packet.readInt();
    const menuId = packet.readInt();

    addOrder(socket, userId, menuId);
}
function RecvUpdateOrderStatus(socket: WebSocket, packet: Packet) {
    const orderId = packet.readInt();
    const orderStatus = packet.readString();

    updateOrderStatus(socket, orderId, orderStatus as OrderStatus);
}
function RecvKitchenConnect(socket: WebSocket, packet: Packet) {
    kitchenConnect(socket);
}
//#endregion

export default hanlder;