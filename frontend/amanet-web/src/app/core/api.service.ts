import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  LifeEventAnalysis,
  OutreachSuggestion,
  ProblemDetails,
  ReviewStatus,
  SearchExecution,
  SearchQuery,
  SocialPost,
} from './api.models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiBaseUrl;

  listQueries(): Observable<SearchQuery[]> {
    return this.get(`${this.base}/search-queries`);
  }
  getQuery(id: string): Observable<SearchQuery> {
    return this.get(`${this.base}/search-queries/${id}`);
  }
  createQuery(queryText: string): Observable<SearchQuery> {
    return this.post(`${this.base}/search-queries`, { queryText });
  }
  executeSearch(id: string): Observable<SearchExecution> {
    return this.post(`${this.base}/search-queries/${id}/search`, {});
  }
  postsForQuery(id: string): Observable<SocialPost[]> {
    return this.get(`${this.base}/search-queries/${id}/posts`);
  }
  getPost(id: string): Observable<SocialPost> {
    return this.get(`${this.base}/posts/${id}`);
  }
  analyzePost(id: string): Observable<LifeEventAnalysis> {
    return this.post(`${this.base}/posts/${id}/analyses`, {});
  }
  getAnalysis(id: string): Observable<LifeEventAnalysis> {
    return this.get(`${this.base}/analyses/${id}`);
  }
  generateSuggestion(id: string): Observable<OutreachSuggestion> {
    return this.post(`${this.base}/analyses/${id}/suggestions`, {});
  }
  listSuggestions(status?: ReviewStatus | ''): Observable<OutreachSuggestion[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    return this.get(`${this.base}/suggestions`, params);
  }
  getSuggestion(id: string): Observable<OutreachSuggestion> {
    return this.get(`${this.base}/suggestions/${id}`);
  }
  editSuggestion(id: string, message: string): Observable<OutreachSuggestion> {
    return this.put(`${this.base}/suggestions/${id}/edit`, { message });
  }
  approveSuggestion(id: string): Observable<OutreachSuggestion> {
    return this.post(`${this.base}/suggestions/${id}/approve`, {});
  }
  rejectSuggestion(id: string): Observable<OutreachSuggestion> {
    return this.post(`${this.base}/suggestions/${id}/reject`, {});
  }

  static errorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const problem = error.error as ProblemDetails | null;
      if (error.status === 0)
        return 'Could not reach the API. Start the Amanet API and check its local HTTPS certificate.';
      if (error.status === 503)
        return (
          problem?.detail ??
          'This capability is unavailable because its external provider is not configured. No external request was made.'
        );
      return problem?.detail ?? problem?.title ?? `The API request failed (${error.status}).`;
    }
    return 'Something went wrong. Please try again.';
  }

  private get<T>(url: string, params?: HttpParams): Observable<T> {
    return this.http.get<T>(url, { params });
  }
  private post<T>(url: string, body: unknown): Observable<T> {
    return this.http.post<T>(url, body);
  }
  private put<T>(url: string, body: unknown): Observable<T> {
    return this.http.put<T>(url, body);
  }
}
