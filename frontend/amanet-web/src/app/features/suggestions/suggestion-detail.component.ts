import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { OutreachSuggestion, ReviewStatus } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, FeedbackComponent],
  templateUrl: './suggestion-detail.component.html',
})
export class SuggestionDetailComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  suggestion: OutreachSuggestion | null = null;
  message = '';
  loading = true;
  busy = false;
  error = '';
  actionError = '';
  actionMessage = '';
  ngOnInit(): void {
    this.load();
  }
  closed(): boolean {
    return !!this.suggestion && ['approved', 'rejected'].includes(this.suggestion.status);
  }
  label(status: ReviewStatus): string {
    return status === 'pendingReview' ? 'Pending review' : status;
  }
  saveEdit(): void {
    if (!this.suggestion) return;
    this.run(this.api.editSuggestion(this.suggestion.id, this.message), (result) => {
      this.suggestion = result;
      this.message = result.reviewedMessage || result.suggestedMessage;
      this.actionMessage = 'Your edit was saved. The draft remains under human review.';
    });
  }
  approve(): void {
    if (!this.suggestion) return;
    this.run(this.api.approveSuggestion(this.suggestion.id), (result) => {
      this.suggestion = result;
      this.actionMessage = 'Approval recorded. No message was sent.';
    });
  }
  reject(): void {
    if (!this.suggestion) return;
    this.run(this.api.rejectSuggestion(this.suggestion.id), (result) => {
      this.suggestion = result;
      this.actionMessage = 'Rejection recorded. No message was sent.';
    });
  }
  private load(): void {
    this.api.getSuggestion(this.route.snapshot.paramMap.get('id')!).subscribe({
      next: (value) => {
        this.suggestion = value;
        this.message = value.reviewedMessage || value.suggestedMessage;
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  private run(
    request: import('rxjs').Observable<OutreachSuggestion>,
    success: (item: OutreachSuggestion) => void,
  ): void {
    this.busy = true;
    this.actionError = '';
    this.actionMessage = '';
    request.subscribe({
      next: (result) => {
        success(result);
        this.busy = false;
      },
      error: (err) => {
        this.actionError = ApiService.errorMessage(err);
        this.busy = false;
      },
    });
  }
}
