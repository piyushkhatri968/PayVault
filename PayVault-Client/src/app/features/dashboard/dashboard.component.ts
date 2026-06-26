import { Component, inject, OnInit } from '@angular/core';
import { AccountService } from '../../services/account.service';
import { AuthService } from '../../services/auth.service';
import { Router, RouterLink } from '@angular/router';
import { AccountResponse } from '../../models/account.mode';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {

  private accountService = inject(AccountService);
  private authService = inject(AuthService);
  private router = inject(Router);

  accounts: AccountResponse[] | null = [];
  isLoading: boolean = false;
  errorMessage: string | null = '';

  ngOnInit(): void {
    this.loadAccounts();
  }

  loadAccounts(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.accountService.getAccounts().subscribe({
      next: (accounts) => {
        this.accounts = accounts;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Could not load your accounts.',
          this.isLoading = false;
      }
    });
  }

  createAccount(): void {
    this.accountService.createAccount({ currency: "PKR" }).subscribe({
      next: () => this.loadAccounts(),
      error: (err) => { this.errorMessage = 'Could not create account.' }
    });
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
