import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink, Router } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { SocialPost } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, RouterLink, FeedbackComponent],
  templateUrl: './post-detail.component.html',
})
export class PostDetailComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  post: SocialPost | null = null;
  loading = true;
  analyzing = false;
  error = '';
  actionError = '';
  ngOnInit(): void {
    this.api.getPost(this.route.snapshot.paramMap.get('id')!).subscribe({
      next: (post) => {
        this.post = post;
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  analyze(): void {
    if (!this.post) return;
    this.analyzing = true;
    this.actionError = '';
    this.api.analyzePost(this.post.id).subscribe({
      next: (analysis) => void this.router.navigate(['/analyses', analysis.id]),
      error: (err) => {
        this.actionError = ApiService.errorMessage(err);
        this.analyzing = false;
      },
    });
  }
}
