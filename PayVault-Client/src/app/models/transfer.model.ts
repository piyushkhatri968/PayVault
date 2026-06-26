export interface TransferRequest {
    fromAccountId: string;
    toAccountId: string;
    amount: number;
    description?: string;
}

export interface TransferResult {
    transactionId: string;
    fromAccountId: string;
    toAccountId: string;
    amount: number;
    fromAccountNewBalance: number;
    completedOn: string;
}