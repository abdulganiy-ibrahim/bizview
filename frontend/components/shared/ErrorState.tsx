type ErrorStateProps = {
    title: string;
    message: string;
    onRetry: () => void;
};

export default function ErrorState({ title, message, onRetry }: ErrorStateProps) {
    return (
        <div role="alert" className="mx-auto my-8 w-full max-w-md rounded-2xl border border-border bg-background-card p-6 text-center">
            <h2 className="text-lg font-semibold text-foreground">{title}</h2>
            <p className="mt-2 text-sm text-muted">{message}</p>
            <button
                type="button"
                onClick={onRetry}
                className="mt-5 w-full cursor-pointer rounded-full bg-primary px-6 py-2.5 text-white sm:w-auto"
            >
                Try again
            </button>
        </div>
    );
}