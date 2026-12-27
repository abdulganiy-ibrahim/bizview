import axios, { type AxiosRequestConfig } from "axios";

const api = axios.create({
    baseURL: `${process.env.NEXT_PUBLIC_API_URL}/api`,
    withCredentials: true, // sends cookies, like credentials: "include"
    timeout: 15000,
});

export async function clientApi<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await api.request<T>({ ...config, url });
    return response.data;
}