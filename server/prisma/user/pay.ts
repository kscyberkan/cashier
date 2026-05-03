import prisma from "..";
import { Prisma, type UserPay } from "../client";
import { InternalServerError } from "http-errors";

export async function getUserPay(userId: number): Promise<UserPay> {
    let userPay: any | null = await prisma.userPay.findUnique({
        where: {
            id: userId
        },
        select: {
            id: true,
            amount: true,
            userId: true,
            user: {
                select: {
                    id: true,
                    username: true,
                }
            }
        },
    })

    if (!userPay) {
        userPay = await prisma.userPay.create({
            data: {
                userId: userId,
                amount: 0,
            },
            include: {
                user: {
                    select: {
                        id: true,
                        username: true,
                    }
                },
            }
        })
    }

    if (!userPay) {
        throw InternalServerError("Failed to create user pay record.");
    }

    return userPay;
}

export async function addUserPay(userId: number, amount: number): Promise<UserPay> {
    const userPay = await getUserPay(userId);

    return await prisma.userPay.update({
        where: { id: userPay.id },
        data: {
            amount: userPay.amount.add(new Prisma.Decimal(amount)),
        },
        include: {
            user: {
                select: {
                    id: true,
                    username: true,
                }
            },
        }
    })
}