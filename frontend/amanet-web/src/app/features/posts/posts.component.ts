import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { ApiService } from '../../core/api.service';
import { SearchQuery, SocialPost } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, FeedbackComponent],
  templateUrl: './posts.component.html',
})
export class PostsComponent implements OnInit {
  private readonly api = inject(ApiService);
  queries: SearchQuery[] = [];
  posts: SocialPost[] = [];
  selectedQueryId = '';
  loading = true;
  error = '';
  ngOnInit(): void {
    this.api.listQueries().subscribe({
      next: (queries) => {
        this.queries = queries;
        this.loadPosts();
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
  loadPosts(): void {
    this.loading = true;
    this.error = '';
    const selected = this.selectedQueryId
      ? this.queries.filter((q) => q.id === this.selectedQueryId)
      : this.queries;
    if (!selected.length) {
      this.posts = [];
      this.loading = false;
      return;
    }
    forkJoin(selected.map((q) => this.api.postsForQuery(q.id))).subscribe({
      next: (groups) => {
        this.posts = groups.flat();
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
}
