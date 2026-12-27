// lib/api/clientApi.ts
import type { AxiosRequestConfig } from "axios";
import { browserApi } from "./browserApi";

export async function clientApi<T>(url: string, config?: AxiosRequestConfig): Promise<T> {
    const response = await browserApi.request<T>({
        timeout: 15000,
        ...config,
        url: `/api/${url}`,
    });
    return response.data;
}