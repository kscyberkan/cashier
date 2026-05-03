import { type Request, type Response } from 'express';
import { register } from '@/prisma/user';
import { getMenuItemCategorys } from '@/prisma/menu/menu_item_category';
import { getMenu } from '@/prisma/menu/menu_item';
import { BadRequest } from 'http-errors';
import { getOrderByUserId, getSumPriceByUserId } from '@/prisma/order';
import { addUserPay, getUserPay } from '@/prisma/user/pay';
import type { User, UserPay } from '@/prisma/client';

export async function callRegister(req: Request, res: Response) {
    const { username, password } = req.body;
    if (username === undefined || password === undefined) {
        throw BadRequest("username and password are required");
    }

    if (username.length < 4) {
        throw BadRequest("username must be at least 4 characters long");
    }

    if (password.length < 8) {
        throw BadRequest("password must be at least 8 characters long");
    }

    return await register(username, password);
}

export async function callGetMenu(req: Request, res: Response) {
    const { page, rowPerPage, categoryId } = req.body;

    return await getMenu(page, rowPerPage, categoryId);
}

export async function callGetMenuCategory(req: Request, res: Response) {
    const { page, rowPerPage } = req.body;
    if (page === undefined || rowPerPage === undefined) {
        throw BadRequest("page and rowPerPage are required");
    }

    return await getMenuItemCategorys(page, rowPerPage);
}

export async function callGetOrder(req: Request, res: Response) {
    const { userId, page, rowPerPage } = req.body;

    return await getOrderByUserId(userId, page, rowPerPage);
}

export async function callGetUserPay(req: Request, res: Response) {
    const { userId } = req.body;
    if (userId === undefined) {
        throw BadRequest("userId is required");
    }

    return await getUserPay(userId);
}

export async function callGetUserPayDifference(req: Request, res: Response): Promise<number> {
    const { userId } = req.body;
    if (userId === undefined) {
        throw BadRequest("userId is required");
    }

    const userPay = await getUserPay(userId);
    const sumPrice = await getSumPriceByUserId(userId);
    return sumPrice - userPay.amount.toNumber();
}

export async function callAddUserPay(req: Request, res: Response): Promise<UserPay> {
    const { userId, amount } = req.body;
    if (userId === undefined || amount === undefined) {
        throw BadRequest("userId and amount are required");
    }

    return await addUserPay(userId, amount);
}