import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';

export enum FeePaymentStatus {
  Paid = 0,
  PartiallyPaid = 1,
  Unpaid = 2
}

export interface FeePaymentStatusDto {
  studentId: string;
  studentName: string;
  admissionNumber: string;
  className: string | null;
  totalFees: number;
  amountPaid: number;
  balance: number;
  status: FeePaymentStatus;
  lastPaymentDate: string | null;
}

export interface PaymentSummaryDto {
  totalStudents: number;
  paidCount: number;
  partiallyPaidCount: number;
  unpaidCount: number;
  totalExpected: number;
  totalCollected: number;
  totalOutstanding: number;
}

@Injectable({
  providedIn: 'root'
})
export class FeePaymentService {
  constructor(private apiService: ApiService) {}

  getStudentPaymentStatuses(filter?: FeePaymentStatus | null): Observable<FeePaymentStatusDto[]> {
    return this.apiService.get<FeePaymentStatusDto[]>('/fee-payment/status', {
      filter: filter == null ? undefined : FeePaymentStatus[filter]
    });
  }

  getPaymentSummary(): Observable<PaymentSummaryDto> {
    return this.apiService.get<PaymentSummaryDto>('/fee-payment/summary');
  }
}
