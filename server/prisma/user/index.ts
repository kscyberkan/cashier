import { BadRequest } from "http-errors";
import prisma from "..";
import { Prisma, type User } from "../client";
import jwt from 'jsonwebtoken';

export class UserData {
    id: number
    username: string
    token: string

    constructor(user: User, token: string) {
        this.id = user.id
        this.username = user.username
        this.token = token
    }
}

export type LoginResponse = {
    success: boolean,
    data: UserData | string
}

export async function login(username: string, password: string): Promise<LoginResponse> {
    const user = await prisma.user.findFirst({
        where: { username: username }
    });

    if (!user) {
        const result: LoginResponse = {
            success: false,
            data: "User not found."
        }

        return result;
    }
    else if (user.password == password) {
        const token = jwt.sign(
            { id: user.id, username: user.username },
            process.env.JWT_SECRET || "secret",
            {
                expiresIn: "1d",
            }
        );

        const result: LoginResponse = {
            success: true,
            data: new UserData(user, token)
        }

        return result;
    }
    else {
        const result: LoginResponse = {
            success: false,
            data: "Invalid Password."
        }

        return result;
    }
}

export async function register(username: string, password: string): Promise<User> {
    try {
        return await prisma.user.create({
            data: {
                username: username,
                password: password
            }
        });
    }
    catch (error) {
        if (error instanceof Prisma.PrismaClientKnownRequestError) {
            if (error.code === 'P2002') {
                throw BadRequest('Username already exists.');
            }
        }
        throw error;
    }
}