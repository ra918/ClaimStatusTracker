
import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';

interface Claim {
  claimNumber: string;
  customerName: string;
  currentStatus: string;
  version: number;
}

interface ClaimDetails extends Claim {
  customerEmail?: string;
  rejectionReason?: string;
  history: {
    previousStatus: string;
    newStatus: string;
    changedBy: string;
    changedAtUtc: string;
    rejectionReason?: string;
  }[];
}

@Component({
  selector: 'app-root',
  imports: [FormsModule, DatePipe],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  claims: Claim[] = [];
  selectedClaim: ClaimDetails | null = null;
  search = '';
  newStatus = '';
  rejectionReason = '';
  message = '';
  error = '';
  loading = false;

get availableStatuses(): string[] {
  if (!this.selectedClaim) return [];

  const transitions: Record<string, string[]> = {
    Lodged: ['UnderAssessment', 'Rejected'],
    UnderAssessment: [
      'AwaitingDocuments',
      'Approved',
      'Rejected'
    ],
    AwaitingDocuments: ['UnderAssessment'],
    Approved: ['RepairInProgress', 'Settled'],
    RepairInProgress: ['Settled'],
    Settled: [],
    Rejected: []
  };

  return transitions[this.selectedClaim.currentStatus] ?? [];
}
 constructor(
  private http: HttpClient,
  private cdr: ChangeDetectorRef
) {}

  ngOnInit(): void {
    this.loadClaims();
  }

loadClaims(): void {
  this.loading = true;

  this.http.get<Claim[]>('/api/claims').subscribe({
    next: data => {
      this.claims = data;
      this.loading = false;
      this.cdr.markForCheck();
    },
    error: () => {
      this.error = 'Unable to load claims.';
      this.loading = false;
      this.cdr.markForCheck();
    }
  });
}

  searchClaims(): void {
    const query = this.search.trim();
    this.http.get<Claim[]>('/api/claims', {
      params: query ? { search: query } : {}
    }).subscribe({
      next: data => this.claims = data,
      error: () => this.error = 'Search failed.'
    });
  }

  selectClaim(claim: Claim): void {
    this.message = '';
    this.error = '';
    this.http.get<ClaimDetails>(
      `/api/claims/${claim.claimNumber}`
    ).subscribe({
      next: data => {
        this.selectedClaim = data;
        this.newStatus = '';
        this.rejectionReason = '';
      },
      error: () => this.error = 'Unable to load claim details.'
    });
  }

updateStatus(): void {
  if (!this.selectedClaim || !this.newStatus) return;

  this.message = '';
  this.error = '';

  // Rejection reason is mandatory
  if (
    this.newStatus === 'Rejected' &&
    !this.rejectionReason.trim()
  ) {
    this.error = 'Rejection reason is required.';
    return;
  }

  // Convert status names to .NET enum values
  const statusValues: Record<string, number> = {
    UnderAssessment: 2,
    AwaitingDocuments: 3,
    Approved: 4,
    RepairInProgress: 5,
    Settled: 6,
    Rejected: 7
  };

  const claim = this.selectedClaim;

  this.http.patch(
    `/api/claims/${claim.claimNumber}/status`,
    {
      newStatus: statusValues[this.newStatus],
      expectedVersion: claim.version,
      rejectionReason: this.rejectionReason.trim() || null
    },
    {
      headers: { 'X-Adjuster-Id': 'adjuster-001' }
    }
  ).subscribe({
    next: () => {
      this.message = 'Claim status updated successfully.';
      this.loadClaims();
      this.selectClaim(claim);
    },
    error: err => {
      this.error = err.error?.message ||
        'Status update failed. Please check the allowed transition.';
    }
  });
}
}
