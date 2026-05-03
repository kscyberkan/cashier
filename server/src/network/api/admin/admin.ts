import { type Request, type Response } from 'express';
import { addMenu } from '@/prisma/menu/menu_item';
import { addMenuItemCategorys } from '@/prisma/menu/menu_item_category';

export async function callAddMenuItem(req: Request, res: Response) {
    const { name, categoryId, image, price, detail } = req.body;
    if (name === undefined || categoryId === undefined || image === undefined || price === undefined || detail === undefined) {
        return res.status(400).json({ error: "name, categoryId, image, price and detail are required" });
    }

    return await addMenu(name, categoryId, image, price, detail);
}

export async function callAddMenuItemCategory(req: Request, res: Response) {
    const { name } = req.body;
    if (name === undefined) {
        return res.status(400).json({ error: "name is required" });
    }

    return await addMenuItemCategorys(name);
}