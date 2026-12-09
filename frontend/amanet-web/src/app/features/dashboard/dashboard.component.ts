import { Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ApiService } from '../../core/api.service';
import { OutreachSuggestion, SearchQuery, SocialPost } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [RouterLink, FeedbackComponent],
  templateUrl: './dashboard.component.html',
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(ApiService);
  loading = true;
  error = '';
  queryCount: number | null = null;
  postCount: number | null = null;
  suggestionCount: number | null = null;

  ngOnInit(): void {
    forkJoin({
      queries: this.api.listQueries(),
      suggestions: this.api.listSuggestions(),
    }).subscribe({
      next: ({
        queries,
        suggestions,
      }: {
        queries: SearchQuery[];
        suggestions: OutreachSuggestion[];
      }) => {
        this.queryCount = queries.length;
        this.suggestionCount = suggestions.length;
        if (!queries.length) {
          this.postCount = 0;
          this.loading = false;
          return;
        }
        forkJoin(queries.map((query) => this.api.postsForQuery(query.id))).subscribe({
          next: (posts: SocialPost[][]) => {
            this.postCount = posts.reduce((sum, group) => sum + group.length, 0);
            this.loading = false;
          },
          error: (error) => {
            this.postCount = null;
            this.error = ApiService.errorMessage(error);
            this.loading = false;
          },
        });
      },
      error: (error) => {
        this.error = ApiService.errorMessage(error);
        this.loading = false;
      },
    });
  }
}
