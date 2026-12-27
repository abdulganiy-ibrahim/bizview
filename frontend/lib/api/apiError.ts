const STATUS_MESSAGES: Record<number, string> = {
    400: "Some of the information sent is not valid. Please check and try again.",
    401: "Please sign in to continue.",
    403: "You don't have permission to do this.",
    404: "We couldn't find what you were looking for.",
    408: "The request took too long. Please try again.",
    409: "This conflicts with existing data. Please refresh and try again.",
    413: "The file or data is too large.",
    422: "Some fields are not valid. Please check and try again.",
    429: "Too many requests. Please wait a moment and try again.",
};

// Only for these statuses is the backend's own message shown to the user
const SHOW_SERVER_MESSAGE = [400, 401, 403, 409, 422];

const DEFAULT_MESSAGE = "Something went wrong. Please try again.";

export class ApiError extends Error {
    /** status is 0 when no usable response came back */
    constructor(message: string, public status = 0, public details?: unknown) {
        super(message);
        this.name = "ApiError";
    }
}

/** Turns a failed response (4xx or 5xx) into an ApiError */
export async function errorFromResponse(response: Response): Promise<ApiError> {
    // The body may be HTML or empty, so parsing is allowed to fail
    const data = await response.json().catch(() => null);
    const serverMessage: unknown = data?.message;

    let message = STATUS_MESSAGES[response.status] ?? DEFAULT_MESSAGE;

    if (response.status >= 500) {
        message = "Our server is having a problem. Please try again shortly.";
    } else if (SHOW_SERVER_MESSAGE.includes(response.status) && typeof serverMessage === "string") {
        message = serverMessage;
    }

    return new ApiError(message, response.status, data);
}

/** Turns anything thrown during a request into an ApiError */
export function toApiError(error: unknown): ApiError {
    if (error instanceof ApiError) return error;

    const name = error instanceof Error || error instanceof DOMException ? error.name : "";

    if (name === "TimeoutError") {
        return new ApiError("The request took too long. Please try again.", 408);
    }
    // fetch throws a TypeError when the server can't be reached (offline, CORS, DNS)
    if (name === "TypeError") {
        return new ApiError("We couldn't reach the server. Check your internet connection.");
    }
    // response.json() throws a SyntaxError when the body is not JSON
    if (name === "SyntaxError") {
        return new ApiError("The server sent an unexpected response. Please try again.");
    }
    return new ApiError(DEFAULT_MESSAGE);
}