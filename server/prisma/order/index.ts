import { BadRequest } from "http-errors";
import prisma from "..";
import { OrderStatus, type Order } from "../client";

export type OrderList = {
    items: Order[];
    currentPage: number;
    rowPerPage: number;
    maxPage: number;
}

export async function getOrder(page: number, rowPerPage: number, status: OrderStatus): Promise<OrderList> {
    const [items, totalCount] = await Promise.all([
        prisma.order.findMany({
            where: {
                status
            },
            skip: page && rowPerPage ? (page - 1) * rowPerPage : undefined,
            take: rowPerPage ? rowPerPage : undefined,
            orderBy: { id: "asc" },
            include: {
                user: {
                    select: {
                        id: true,
                        username: true,
                    }
                },
            }
        }),
        prisma.order.count()
    ]);

    const maxPage = Math.ceil(totalCount / rowPerPage);
    if (page > maxPage) {
        throw BadRequest(`page must be <= ${maxPage}`);
    }

    return { items, currentPage: page, rowPerPage, maxPage };
}

export async function getOrderByUserId(userId: number, page: number, rowPerPage: number): Promise<OrderList> {
    const [items, totalCount] = await Promise.all([
        prisma.order.findMany({
            skip: page && rowPerPage ? (page - 1) * rowPerPage : undefined,
            take: rowPerPage ? rowPerPage : undefined,
            where: { userId },
            orderBy: { id: "asc" },
            include: {
                user: {
                    select:
                    {
                        id: true,
                        username: true
                    }
                },
            }
        }),
        prisma.order.count({
            where: {
                userId
            }
        })
    ]);


    const maxPage = Math.ceil(totalCount / rowPerPage);
    if (page > maxPage) {
        throw BadRequest(`page must be <= ${maxPage}`);
    }

    return { items, currentPage: page, rowPerPage, maxPage };
}


export async function getSumPriceByUserId(userId: number): Promise<number> {
    const orders = await prisma.order.findMany({
        where: { userId },
        include: {
            menuItem: true,
        },
    });

    const totalPrice = orders.reduce((acc, order) => {
        return acc + order.menuItem.price.toNumber();
    }, 0);


    return totalPrice;
}

export async function changeOrderStatus(id: number, status: OrderStatus): Promise<Order> {
    const order = await prisma.order.update({
        data: {
            status
        },
        where: {
            id
        },
        include: {
            menuItem: true,
            user: {
                select: {
                    id: true,
                    username: true,
                }
            },
        }
    });

    return order;
}

export async function addOrder(userId: number, menuId: number): Promise<Order> {
    const orders = await prisma.order.create({
        data: {
            userId,
            menuId,
        },
        include: {
            menuItem: true,
            user: {
                select: {
                    id: true,
                    username: true,
                }
            },
        }
    });

    return orders;
}