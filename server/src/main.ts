
import WebSocket from 'ws';
import { SendAcceptKitchenConnect, SendAcceptLogin, SendShowDialog, SendUpdateOrder } from './network/handler';
import { UserData, login as userLogin, type LoginResponse } from '@/prisma/user'
import { addOrder as addOrderDB, changeOrderStatus } from '@/prisma/order';
import { OrderStatus, Prisma } from '@/prisma/client';
import { BadRequest } from 'http-errors';

export class Remote {
    socket: WebSocket
    user: UserData

    constructor(socket: WebSocket, user: UserData) {
        this.socket = socket
        this.user = user
    }
}

export const socketList: Map<WebSocket, Remote> = new Map<WebSocket, Remote>();
const kitchenList: Map<WebSocket, string> = new Map<WebSocket, string>();

export function getRemoteByUserId(userId: number): Remote | undefined {
    return socketList.entries().find(([_, remote]) => remote.user.id === userId)?.[1];
}

export async function kitchenConnect(socket: WebSocket) {
    kitchenList.set(socket, "name");
    SendAcceptKitchenConnect(socket);
}

export async function updateOrderStatus(socket: WebSocket, orderId: number, status: OrderStatus) {
    try {
        await changeOrderStatus(orderId, status);
        boardcastKitchen((s) => SendUpdateOrder(s))
    }
    catch (error) {
        if (error instanceof Prisma.PrismaClientKnownRequestError) {
            if (error.code === "P2025") {
                SendShowDialog(socket, "ไม่พบรายการอาหารนี้")
            }
        }
    }
}

export async function login(socket: WebSocket, username: string, password: string) {
    const response: LoginResponse = await userLogin(username, password);

    if (response.success) {
        const user: UserData = response.data as UserData;
        let remote = new Remote(socket, user);

        const existingRemote = getRemoteByUserId(user.id);
        if (existingRemote) {
            SendShowDialog(existingRemote.socket, "You are already logged in from another device.");
            existingRemote.socket.close();

            remote.socket = socket;
            remote = existingRemote;
        }

        socketList.set(socket, remote);
        SendAcceptLogin(socket, user);
    }
    else {
        SendShowDialog(socket, response.data as string);
    }
}

export async function addOrder(socket: WebSocket, userId: number, menuId: number) {
    try {
        const order = await addOrderDB(userId, menuId);
        if (order) {
            SendUpdateOrder(socket);
            boardcastKitchen((s) => SendUpdateOrder(s))
        }
    } catch (error) {
        if (error instanceof Prisma.PrismaClientKnownRequestError) {
            if (error.code === 'P2003') {
                throw BadRequest('ไม่พบข้อมูลที่อ้างถึง (foreign key)');
            }
        }
        throw error;
    }
}

export function disconnect(socket: WebSocket) {
    if (socketList.get(socket)) socketList.delete(socket);
    if (kitchenList.get(socket)) kitchenList.delete(socket);
}

function boardcastKitchen(func: (socket: WebSocket) => void) {
    kitchenList.forEach((_, key: WebSocket) => func(key));
}