import { Component, OnInit, inject } from '@angular/core';
import { DatePipe, PercentPipe } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ApiService } from '../../core/api.service';
import { LifeEventAnalysis, SocialPost } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, PercentPipe, RouterLink, FeedbackComponent],
  templateUrl: './analysis-detail.component.html',
})
export class AnalysisDetailComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  analysis: LifeEventAnalysis | null = null;
  post: SocialPost | null = null;
  loading = true;
  generating = false;
  error = '';
  actionError = '';
  ngOnInit(): void {
    this.api.getAnalysis(this.route.snapshot.paramMap.get('id')!).subscribe({
      next: (analysis) => {
        this.analysis = analysis;
        this.loading = false;
        this.api.getPost(analysis.socialPostId).subscribe({ next: (post) => (this.post = post) });
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  eventLabel(type: string): string {
    return (
      (
        {
          newBaby: 'New baby',
          homePurchase: 'Home purchase',
          bereavement: 'Bereavement',
          businessStart: 'Business start',
          other: 'Other life event',
        } as Record<string, string>
      )[type] ?? type
    );
  }
  generate(): void {
    if (!this.analysis) return;
    this.generating = true;
    this.actionError = '';
    this.api.generateSuggestion(this.analysis.id).subscribe({
      next: (suggestion) => void this.router.navigate(['/suggestions', suggestion.id]),
      error: (err) => {
        this.actionError = ApiService.errorMessage(err);
        this.generating = false;
      },
    });
  }
}
