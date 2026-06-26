export interface AccountResponse {
    id: string;
    currency: string;
    balance: number;
    createdOn: string
}

export interface CreateAccountRequest {
    currency: string;
}