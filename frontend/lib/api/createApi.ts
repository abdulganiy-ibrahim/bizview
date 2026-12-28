import axios from 'axios';

export function createApi(cookie?: string) {
    return axios.create({
        baseURL: typeof window === "undefined" ? process.env.API_URL : "",
        withCredentials: true, // browser: send cookies automatically
        headers: cookie ? { Cookie: cookie } : {}, // server: forward them by hand
    });
}