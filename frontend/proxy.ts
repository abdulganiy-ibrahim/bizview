import { NextResponse, type NextRequest } from "next/server";
import { isProtectedPath } from "@/lib/auth/authRoutes";
import { redirectToSignUp } from "@/lib/auth/redirectToSignUp";

const AUTH_COOKIE = ".AspNetCore.Identity.Application";

export async function proxy(request: NextRequest) {
    // Public pages need no check
    if (!isProtectedPath(request.nextUrl.pathname)) return NextResponse.next();

    if (!request.cookies.has(AUTH_COOKIE)) {
        return redirectToSignUp(request, NextResponse.next(), "login-required");
    }

    // If the backend can't be reached, don't log the user out
    const me = await fetch(`${process.env.API_URL}/api/auth/me`, {
        headers: { Cookie: request.cookies.toString() },
        cache: "no-store",
    }).catch(() => null);

    if (me?.status === 401) {
        const redirect = redirectToSignUp(request, NextResponse.next(), "session-expired");
        redirect.cookies.delete(AUTH_COOKIE);
        return redirect;
    }

    // Pass on a renewed cookie if ASP.NET sent one
    const response = NextResponse.next();
    me?.headers.getSetCookie().forEach((c) => response.headers.append("Set-Cookie", c));
    return response;
}

export const config = {
    matcher: [
        "/((?!api/|_next/static|_next/image|favicon.ico|.*\\.(?:svg|png|jpg|jpeg|gif|webp|ico)$).*)",
    ],
};