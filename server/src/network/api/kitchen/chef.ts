import { type Request, type Response } from 'express';
import { getOrder } from '@/prisma/order';

export async function callGetOrder(req: Request, res: Response) {
    const { page, rowPerPage, status } = req.body;
    const orders = await getOrder(page, rowPerPage, status);
    return orders;

}