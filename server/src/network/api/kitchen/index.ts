import express from 'express';
import cb from '@network/api/make-callback'
import { callGetOrder } from './chef';

const router = express.Router()

const version = 'v1';
const moduleName = 'kitchen';

//#region chef
router.route(`/${version}/${moduleName}/chef/get_order`).post(cb(callGetOrder));
//#endregion

export default router