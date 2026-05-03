import { InternalServerError, isHttpError } from 'http-errors';
import type { Request, Response } from 'express';

export type Controller = (req: Request, res: Response) => Promise<any>;

export default (controller: Controller) => (req: Request, res: Response) => {
    controller(req, res)
        .then((controllerResponse: any) => {
            const allowedOrigins = ['http://localhost:3000'];
            const origin = req.headers.origin;
            if (origin !== undefined && allowedOrigins.includes(origin)) {
                res.setHeader('Access-Control-Allow-Origin', origin);
            }
            res.header('Access-Control-Allow-Credential', 'true');
            res.header('Access-Control-Allow-Headers', '*');
            res.status(200).json({
                success: true,
                code: 200,
                data: controllerResponse,
            });
        })
        .catch((error: any) => {
            if (isHttpError(error)) {
                const { statusCode } = error;
                return res.status(statusCode).json({
                    success: false,
                    code: statusCode,
                    error: error,
                });
            } else {
                const httpError = new InternalServerError(error.message);
                return res.status(httpError.statusCode).json({
                    success: false,
                    code: httpError.statusCode,
                    error: httpError,
                });
            }
        });
};