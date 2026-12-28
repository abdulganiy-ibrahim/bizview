"use client";

import { startTransition } from "react";
import { useRouter } from "next/navigation";
import ErrorState from "@/components/shared/ErrorState";

export default function Error({ reset }: { reset: () => void }) {
    const router = useRouter();

    const retry = () =>
        startTransition(() => {
            router.refresh(); // fetch the server data again
            reset(); // clear the error
        });

    return (
        <ErrorState
            title="We couldn't load your dashboard"
            message="Something went wrong on our side. Please try again in a moment."
            onRetry={retry}
        />
    );
}