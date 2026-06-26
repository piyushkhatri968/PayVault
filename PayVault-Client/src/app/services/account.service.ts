import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { AccountResponse, CreateAccountRequest } from "../models/account.mode";

@Injectable({ providedIn: 'root' })
export class AccountService {
    private http = inject(HttpClient);
    private readonly apiUrl = 'http://localhost:5054/api/accounts'

    getAccounts(): Observable<AccountResponse[]> {
        return this.http.get<AccountResponse[]>(this.apiUrl);
    }

    createAccount(request: CreateAccountRequest): Observable<AccountResponse> {
        return this.http.post<AccountResponse>(this.apiUrl, request);
    }
}