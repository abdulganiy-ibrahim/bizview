import 'server-only';

import { cookies } from 'next/headers';
import { createApi } from './createApi';

export async function getServerApi() {
    const cookieStore = await cookies();
    return createApi(cookieStore.toString());
}