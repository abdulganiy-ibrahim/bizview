"use client";

import { useState } from "react";
import { authService } from "@/services/auth.service";
import { getUserFriendlyError } from "@/lib/api/errorHandler";

export function useLogout() {
    const [loading, setLoading] = useState(false);

    const logout = async () => {
        setLoading(true);

        try {
            await authService.logout();
            return { error: null };
        } catch (error) {
            return { error: { message: getUserFriendlyError(error) } };
        } finally {
            setLoading(false);
        }
    };

    return { logout, loading };
}