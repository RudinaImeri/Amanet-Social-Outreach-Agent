import { Routes } from '@angular/router';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { QueriesComponent } from './features/queries/queries.component';
import { QueryDetailComponent } from './features/queries/query-detail.component';
import { PostsComponent } from './features/posts/posts.component';
import { PostDetailComponent } from './features/posts/post-detail.component';
import { AnalysisDetailComponent } from './features/analysis/analysis-detail.component';
import { SuggestionsComponent } from './features/suggestions/suggestions.component';
import { SuggestionDetailComponent } from './features/suggestions/suggestion-detail.component';

export const routes: Routes = [
  { path: '', component: DashboardComponent, title: 'Dashboard | Amanet' },
  { path: 'queries', component: QueriesComponent, title: 'Search queries | Amanet' },
  { path: 'queries/:id', component: QueryDetailComponent, title: 'Search query | Amanet' },
  { path: 'posts', component: PostsComponent, title: 'Social posts | Amanet' },
  { path: 'posts/:id', component: PostDetailComponent, title: 'Social post | Amanet' },
  {
    path: 'analyses/:id',
    component: AnalysisDetailComponent,
    title: 'Life event analysis | Amanet',
  },
  { path: 'suggestions', component: SuggestionsComponent, title: 'Outreach suggestions | Amanet' },
  {
    path: 'suggestions/:id',
    component: SuggestionDetailComponent,
    title: 'Outreach suggestion | Amanet',
  },
  { path: '**', redirectTo: '' },
];
