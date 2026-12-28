import { NextResponse, type NextRequest } from "next/server";
import { isProtectedPath } from "@/lib/auth/authRoutes";
import { redirectToSignUp } from "@/lib/auth/redirectToSignUp";

const AUTH_COOKIE = ".AspNetCore.Identity.Application";

export async function proxy(request: NextRequest) {
    // Public pages need no check
    if (!isProtectedPath(request.nextUrl.pathname)) return NextResponse.next();

    if (isProtectedPath(request.nextUrl.pathname) && !request.cookies.has(AUTH_COOKIE)) {
        return redirectToSignUp(request, NextResponse.next(), "login-required");
    }

    return NextResponse.next();
}

export const config = {
    matcher: [
        "/((?!api/|_next/static|_next/image|favicon.ico|.*\\.(?:svg|png|jpg|jpeg|gif|webp|ico)$).*)",
    ],
};