import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TransferService } from '../../services/transfer.service';
import { TransferResult } from '../../models/transfer.model';
import { RouterLink } from "@angular/router";
import { DecimalPipe } from '@angular/common';
import { TransferOptions } from '../../models/transferOptions.model';

@Component({
  selector: 'app-transfer',
  imports: [RouterLink, ReactiveFormsModule, DecimalPipe],
  templateUrl: './transfer.component.html',
  styleUrl: './transfer.component.css'
})
export class TransferComponent implements OnInit {
  private fb = inject(FormBuilder);
  private transferService = inject(TransferService)

  errorMessages: string[] = [];
  result: TransferResult | null = null;
  isSubmitting: boolean = false;

  isFormLoading: boolean = false

  transferOptions: TransferOptions | null = null;

  transferForm = this.fb.group({
    fromAccountId: ['', [Validators.required]],
    toAccountId: ['', [Validators.required]],
    amount: [null as number | null, [Validators.required, Validators.min(0.01)]],
    description: [''],
  })

  ngOnInit(): void {
    this.getTransferOptions();
  }

  getTransferOptions(): void {
    this.isFormLoading = true;
    this.transferService.getTransferOptions().subscribe({
      next: (response) => {
        this.transferOptions = response;
        this.isFormLoading = false
      },
      error: () => {
        this.isFormLoading = false;
      },
    })
  };

  onSubmit(): void {
    if (this.transferForm.invalid) {
      this.transferForm.markAllAsTouched();
      return;
    }

    this.isSubmitting = true;
    this.errorMessages = [];
    this.result = null;

    const v = this.transferForm.value;

    this.transferService.transfer({
      fromAccountId: v.fromAccountId!,
      toAccountId: v.toAccountId!,
      amount: v.amount!,
      description: v.description ?? ''
    }).subscribe({
      next: (response: TransferResult) => {
        this.result = response;
        this.isSubmitting = false;
        this.getTransferOptions();
        this.transferForm.reset();
      },
      error: (err) => {
        this.isSubmitting = false;
        this.errorMessages = this.extractErrors(err);
      }
    })
  }

  private extractErrors(err: any): string[] {
    if (err.error?.errors) {
      return Object.values(err.error.errors).flat() as string[];
    }
    if (err.error?.detail) {
      return [err.error.detail];
    }
    return ['Transfer failed. Please try again.'];
  }
}
