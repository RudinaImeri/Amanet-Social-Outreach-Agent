import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { DatePipe } from '@angular/common';
import { ApiService } from '../../core/api.service';
import { SearchExecution, SearchQuery, SocialPost } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [RouterLink, DatePipe, FeedbackComponent],
  templateUrl: './query-detail.component.html',
})
export class QueryDetailComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  query: SearchQuery | null = null;
  posts: SocialPost[] = [];
  loading = true;
  running = false;
  error = '';
  actionError = '';
  execution: SearchExecution | null = null;
  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    forkJoin({ query: this.api.getQuery(id), posts: this.api.postsForQuery(id) }).subscribe({
      next: (data) => {
        this.query = data.query;
        this.posts = data.posts;
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  execute(): void {
    if (!this.query) return;
    this.running = true;
    this.actionError = '';
    this.api.executeSearch(this.query.id).subscribe({
      next: (result) => {
        this.execution = result;
        this.query = { ...this.query!, status: result.status };
        this.running = false;
        this.api.postsForQuery(this.query.id).subscribe({ next: (posts) => (this.posts = posts) });
      },
      error: (err) => {
        this.actionError = ApiService.errorMessage(err);
        this.running = false;
      },
    });
  }
}
