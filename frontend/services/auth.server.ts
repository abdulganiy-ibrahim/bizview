import "server-only";
import axios from "axios";
import { cookies } from "next/headers";
import { authService } from "@/services/auth.service";
import type { User } from "@/types/authType";

export async function getCurrentUser(): Promise<User | null> {
    const cookieStore = await cookies();

    try {
        return await authService.getCurrentUser({
            headers: { Cookie: cookieStore.toString() },
        });
    } catch (error) {
        if (axios.isAxiosError(error) && error.response?.status === 401) return null;
        throw error;
    }
}