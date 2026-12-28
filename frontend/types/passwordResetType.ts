// Mirrors the request records in the .NET API.
export interface ForgotPasswordRequest {
    email: string;
}

export interface ResetPasswordRequest {
    email: string;
    token: string;
    newPassword: string;
}

// Both endpoints reply with { message } on success.
export interface PasswordResetMessageResponse {
    message: string;
}