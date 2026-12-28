import Link from 'next/link';
import { LinkIcon } from 'lucide-react';
import { SIGN_UP_PATH } from '@/lib/auth/authRoutes';
import { iconBadgeClass, primaryButtonClass } from './authStyles';

/** Shown when the page is opened without an email and token in the URL. */
export default function InvalidResetLink() {
    return (
        <div className="flex w-full max-w-sm flex-col items-center text-center">
            <span className={iconBadgeClass}>
                <LinkIcon className="size-7" />
            </span>

            <h1 className="text-2xl font-semibold text-foreground">This link isn&apos;t valid</h1>
            <p className="mt-2 text-sm leading-relaxed text-text-secondary">
                Open the link from your email again, or request a new one from the log in
                page.
            </p>

            <Link href={SIGN_UP_PATH} className={`${primaryButtonClass} mt-8`}>
                Back to log in
            </Link>
        </div>
    );
}