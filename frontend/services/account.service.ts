import { clientApi } from "@/lib/api/clientApi";
import type {
    PasswordResetMessageResponse,
    ForgotPasswordRequest,
    ResetPasswordRequest,
} from "@/types/passwordResetType";

export const accountService = {
    forgotPassword: (data: ForgotPasswordRequest) =>
        clientApi<PasswordResetMessageResponse>("account/forgot-password", {
            method: "POST",
            data,
        }),

    resetPassword: (data: ResetPasswordRequest) =>
        clientApi<PasswordResetMessageResponse>("account/reset-password", {
            method: "POST",
            data,
        }),
};