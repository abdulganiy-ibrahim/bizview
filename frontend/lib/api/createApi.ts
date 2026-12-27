import axios from 'axios';

export function createApi(cookie?: string) {
    return axios.create({
        baseURL: process.env.NEXT_PUBLIC_API_URL,
        withCredentials: true, // browser: send cookies automatically
        headers: cookie ? { Cookie: cookie } : {}, // server: forward them by hand
    });
}