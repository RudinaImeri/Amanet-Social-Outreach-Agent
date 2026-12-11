export type SearchQueryStatus = 'pending' | 'completed' | 'failed';
export type ReviewStatus = 'pendingReview' | 'approved' | 'edited' | 'rejected';
export type LifeEventType = 'newBaby' | 'homePurchase' | 'bereavement' | 'businessStart' | 'other';

export interface SearchQuery {
  id: string;
  queryText: string;
  createdAtUtc: string;
  status: SearchQueryStatus;
}

export interface SocialPost {
  id: string;
  searchQueryId: string;
  platform: string;
  postText: string;
  sourceReference: string | null;
  publishedAtUtc: string | null;
  collectedAtUtc: string;
  isSampleData: boolean;
}

export interface LifeEventAnalysis {
  id: string;
  socialPostId: string;
  lifeEventType: LifeEventType;
  confidence: number;
  rationale: string;
  relevantContext: string;
  analyzedAtUtc: string;
}

export interface OutreachSuggestion {
  id: string;
  lifeEventAnalysisId: string;
  suggestedMessage: string;
  status: ReviewStatus;
  reviewedMessage: string | null;
  createdAtUtc: string;
  reviewedAtUtc: string | null;
}

export interface SearchExecution {
  queryId: string;
  status: SearchQueryStatus;
  postsFound: number;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}
