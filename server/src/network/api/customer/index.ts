import express from 'express';
import cb from '@network/api/make-callback'
import {
    callAddUserPay,
    callGetMenu,
    callGetMenuCategory,
    callGetOrder,
    callGetUserPay,
    callRegister,
    callGetUserPayDifference
} from './user';

const router = express.Router()

const version = 'v1';
const moduleName = 'customer';

//#region chef
router.route(`/${version}/${moduleName}/user/register`).post(cb(callRegister));
router.route(`/${version}/${moduleName}/user/get_menu`).post(cb(callGetMenu));
router.route(`/${version}/${moduleName}/user/get_menu_category`).post(cb(callGetMenuCategory));
router.route(`/${version}/${moduleName}/user/get_order`).post(cb(callGetOrder));
router.route(`/${version}/${moduleName}/user/get_user_pay`).post(cb(callGetUserPay));
router.route(`/${version}/${moduleName}/user/get_difference`).post(cb(callGetUserPayDifference));
router.route(`/${version}/${moduleName}/user/add_user_pay`).post(cb(callAddUserPay));
//#endregion

export default router