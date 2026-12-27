import { clientApi } from "@/lib/api/clientApi";
import type { LoginRequest, RegisterRequest, User } from "@/types/authType";

export const authService = {
    register: (data: RegisterRequest) =>
        clientApi<void>("auth/register", { method: "POST", data }),

    login: (data: LoginRequest) =>
        clientApi<void>("auth/login", { method: "POST", data }),

    me: () => clientApi<User>("auth/me"),
};