
import express, { type NextFunction, type Request, type Response } from 'express';
import cb from '@network/api/make-callback'
import { callAddMenuItem, callAddMenuItemCategory } from './admin';

const router = express.Router()

const version = 'v1';
const moduleName = 'admin';

const allowAdminOnly = (req: Request, res: Response, next: NextFunction) => {

    if (req.headers["admin_secret"] === process.env.ADMIN_SECRET) {
        next();
    }
    else {
        res.status(403).json({ error: "Forbidden" });
    }
}

//#region admin
router.route(`/${version}/${moduleName}/add_menu_item`).post(allowAdminOnly, cb(callAddMenuItem));
router.route(`/${version}/${moduleName}/add_menu_item_category`).post(allowAdminOnly, cb(callAddMenuItemCategory));
//#endregion

export default router