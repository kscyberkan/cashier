import express from 'express'
import admin from "@/src/network/api/admin/index";
import customer from "@/src/network/api/customer/index";
import kitchen from "@/src/network/api/kitchen";

const router = express.Router()

router.use(admin);
router.use(customer);
router.use(kitchen);

export default router;