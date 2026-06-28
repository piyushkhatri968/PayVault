export interface AccountOption {
    id: string;
    label: string;
    balance?: number;
}

export interface TransferOptions {
    fromOptions: AccountOption[];
    toOptions: AccountOption[];
}
