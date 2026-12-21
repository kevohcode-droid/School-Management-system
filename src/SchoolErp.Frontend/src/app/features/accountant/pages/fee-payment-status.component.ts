import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import {
  FeePaymentService,
  FeePaymentStatus,
  FeePaymentStatusDto,
  PaymentSummaryDto
} from '../../../services/fee-payment.service';

@Component({
  selector: 'app-fee-payment-status',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './fee-payment-status.component.html',
  styleUrl: './fee-payment-status.component.css'
})
export class FeePaymentStatusComponent implements OnInit {
  readonly statuses = FeePaymentStatus;
  readonly filters: { label: string; value: FeePaymentStatus | null }[] = [
    { label: 'All', value: null },
    { label: 'Paid', value: FeePaymentStatus.Paid },
    { label: 'Partially Paid', value: FeePaymentStatus.PartiallyPaid },
    { label: 'Unpaid', value: FeePaymentStatus.Unpaid }
  ];

  selectedFilter: FeePaymentStatus | null = null;
  students: FeePaymentStatusDto[] = [];
  summary: PaymentSummaryDto | null = null;
  isLoading = true;
  errorMessage: string | null = null;

  constructor(private feePaymentService: FeePaymentService) {}

  ngOnInit(): void {
    this.loadData();
  }

  get displayedSummary(): PaymentSummaryDto {
    if (this.selectedFilter === null && this.summary) {
      return this.summary;
    }

    return {
      totalStudents: this.students.length,
      paidCount: this.students.filter(student => student.status === FeePaymentStatus.Paid).length,
      partiallyPaidCount: this.students.filter(student => student.status === FeePaymentStatus.PartiallyPaid).length,
      unpaidCount: this.students.filter(student => student.status === FeePaymentStatus.Unpaid).length,
      totalExpected: this.students.reduce((total, student) => total + student.totalFees, 0),
      totalCollected: this.students.reduce((total, student) => total + student.amountPaid, 0),
      totalOutstanding: this.students.reduce((total, student) => total + student.balance, 0)
    };
  }

  get paidCollected(): number {
    return this.students
      .filter(student => student.status === FeePaymentStatus.Paid)
      .reduce((total, student) => total + student.amountPaid, 0);
  }

  get partiallyPaidTotal(): number {
    return this.students
      .filter(student => student.status === FeePaymentStatus.PartiallyPaid)
      .reduce((total, student) => total + student.amountPaid, 0);
  }

  get unpaidOutstanding(): number {
    return this.students
      .filter(student => student.status === FeePaymentStatus.Unpaid)
      .reduce((total, student) => total + student.balance, 0);
  }

  loadData(): void {
    this.isLoading = true;
    this.errorMessage = null;

    this.feePaymentService.getStudentPaymentStatuses(this.selectedFilter).subscribe({
      next: students => {
        this.students = students;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load fee payment statuses. Please try again.';
        this.isLoading = false;
      }
    });

    if (!this.summary) {
      this.feePaymentService.getPaymentSummary().subscribe({
        next: summary => this.summary = summary,
        error: () => {
          this.errorMessage = 'Unable to load the payment summary. Please try again.';
        }
      });
    }
  }

  selectFilter(filter: FeePaymentStatus | null): void {
    if (this.selectedFilter === filter) {
      return;
    }

    this.selectedFilter = filter;
    this.loadData();
  }

  formatCurrency(value: number): string {
    return new Intl.NumberFormat('en-KE', {
      style: 'currency',
      currency: 'KES',
      minimumFractionDigits: 2
    }).format(value);
  }

  getStatusLabel(status: FeePaymentStatus): string {
    return FeePaymentStatus[status] === 'PartiallyPaid'
      ? 'Partially Paid'
      : FeePaymentStatus[status];
  }

  getStatusClass(status: FeePaymentStatus): string {
    switch (status) {
      case FeePaymentStatus.Paid:
        return 'status-badge--paid';
      case FeePaymentStatus.PartiallyPaid:
        return 'status-badge--partial';
      case FeePaymentStatus.Unpaid:
        return 'status-badge--unpaid';
      default:
        return 'status-badge--unpaid';
    }
  }
}
