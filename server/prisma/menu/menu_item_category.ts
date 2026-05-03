import { BadRequest } from "http-errors";
import prisma from "..";
import type { MenuItemCategory } from "../client";

export type MenuCategory = {
    items: MenuItemCategory[];
    currentPage: number;
    rowPerPage: number;
    maxPage: number;
}

export async function getMenuItemCategorys(page: number, rowPerPage: number): Promise<MenuCategory> {
    if (page < 1 || rowPerPage <= 0) {
        throw BadRequest("page must be > 0 and rowPerPage must be > 0");
    }

    const [items, totalCount] = await Promise.all([
        prisma.menuItemCategory.findMany({
            skip: page && rowPerPage ? (page - 1) * rowPerPage : undefined,
            take: rowPerPage ? rowPerPage : undefined,
            orderBy: { id: "asc" },
        }),
        prisma.menuItem.count()
    ]);


    const maxPage = Math.ceil(totalCount / rowPerPage);
    if (page > maxPage) {
        throw BadRequest(`page must be <= ${maxPage}`);
    }

    return { items, currentPage: page, rowPerPage, maxPage };
}

export async function addMenuItemCategorys(name: string): Promise<MenuItemCategory> {
    return await prisma.menuItemCategory.create({
        data: {
            name
        },
    })
}