import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { OutreachSuggestion, ReviewStatus } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, FeedbackComponent],
  templateUrl: './suggestions.component.html',
})
export class SuggestionsComponent implements OnInit {
  private readonly api = inject(ApiService);
  suggestions: OutreachSuggestion[] = [];
  status: ReviewStatus | '' = '';
  loading = true;
  error = '';
  ngOnInit(): void {
    this.load();
  }
  load(): void {
    this.loading = true;
    this.error = '';
    this.api.listSuggestions(this.status).subscribe({
      next: (items) => {
        this.suggestions = items;
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  label(status: ReviewStatus): string {
    return status === 'pendingReview' ? 'Pending review' : status;
  }
}
