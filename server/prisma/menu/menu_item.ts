import { BadRequest } from "http-errors";
import prisma from "..";
import { Prisma, type MenuItem } from "../client";

export type Menu = {
    items: MenuItem[];
    currentPage: number;
    rowPerPage: number;
    maxPage: number;
}

export async function getMenu(page: number, rowPerPage: number, categoryId: number): Promise<Menu> {
    if (page !== undefined || rowPerPage !== undefined) {
        if (page < 1 || rowPerPage <= 0) {
            throw BadRequest("page must be > 0 and rowPerPage must be > 0");
        }
    }

    const [items, totalCount] = await Promise.all([
        prisma.menuItem.findMany({
            skip: page && rowPerPage? (page - 1) * rowPerPage : undefined,
            take: rowPerPage ? rowPerPage : undefined,
            where: { categoryId, active: true },
            orderBy: { id: "asc" },
            include: { category: true }
        }),
        prisma.menuItem.count({
            where: {
                categoryId
            }
        })
    ]);


    const maxPage = Math.ceil(totalCount / rowPerPage);
    if (page > maxPage) {
        throw BadRequest(`page must be <= ${maxPage}`);
    }

    return { items, currentPage: page, rowPerPage, maxPage };
}

export async function addMenu(name: string, categoryId: number, image: string, price: number, detail: string): Promise<MenuItem> {
    return await prisma.menuItem.create({
        data: {
            name,
            categoryId,
            image,
            price: new Prisma.Decimal(price),
            detail,
            active: true
        },
    })
}