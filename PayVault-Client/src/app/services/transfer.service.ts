import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { TransferRequest, TransferResult } from "../models/transfer.model";

@Injectable({ providedIn: "root" })
export class TransferService {
    private readonly apiUrl = 'http://localhost:5054/api/transfers';
    private readonly http = inject(HttpClient)

    transfer(request: TransferRequest): Observable<TransferResult> {
        return this.http.post<TransferResult>(this.apiUrl, request);
    }
}