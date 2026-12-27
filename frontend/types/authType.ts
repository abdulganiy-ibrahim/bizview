export type RegisterRequest = {
    username: string;
    email: string;
    password: string;
};

export type LoginRequest = Pick<RegisterRequest, "email" | "password">;

export type User = {
    id: string;
    username: string;
    email: string;
    lastSignInAt?: Date;
    createdAt: Date;
};