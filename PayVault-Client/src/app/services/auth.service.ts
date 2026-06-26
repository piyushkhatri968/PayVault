import { Observable, tap } from "rxjs";
import { AuthResponse, LoginRequest, RegisterRequest } from "../models/auth.model";
import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";

@Injectable({providedIn: 'root'})
export class AuthService{
    private http = inject(HttpClient);
    private readonly apiUrl = 'http://localhost:5054/api/auth';
    private readonly tokenKey = 'payvault_token'

    register(request: RegisterRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${this.apiUrl}/register`, request).pipe(tap(response => this.storeSession(response)));
    }

    login(request: LoginRequest): Observable<AuthResponse> {
        return this.http.post<AuthResponse>(`${this.apiUrl}/login`, request).pipe(
        tap(response => this.storeSession(response))
        );
    }

    getToken(): string | null{
        return localStorage.getItem(this.tokenKey);
    }

    isLoggedIn(): boolean{
        return this.getToken() != null;
    }

    logout(): void{
        return localStorage.removeItem(this.tokenKey);
    }

    private storeSession(response: AuthResponse): void{
        localStorage.setItem(this.tokenKey, response.token);
    }
}