import { Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { SearchQuery } from '../../core/api.models';
import { FeedbackComponent } from '../../shared/feedback.component';

@Component({
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, FeedbackComponent],
  templateUrl: './queries.component.html',
})
export class QueriesComponent implements OnInit {
  private readonly api = inject(ApiService);
  queries: SearchQuery[] = [];
  queryText = '';
  loading = true;
  saving = false;
  error = '';
  actionError = '';
  ngOnInit(): void {
    this.load();
  }
  create(): void {
    if (!this.queryText.trim()) return;
    this.saving = true;
    this.actionError = '';
    this.api.createQuery(this.queryText.trim()).subscribe({
      next: (query) => {
        this.queries = [query, ...this.queries];
        this.queryText = '';
        this.saving = false;
      },
      error: (err) => {
        this.actionError = ApiService.errorMessage(err);
        this.saving = false;
      },
    });
  }
  private load(): void {
    this.api.listQueries().subscribe({
      next: (items) => {
        this.queries = items;
        this.loading = false;
      },
      error: (err) => {
        this.error = ApiService.errorMessage(err);
        this.loading = false;
      },
    });
  }
}
