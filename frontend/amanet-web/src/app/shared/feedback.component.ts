import { Component, input } from '@angular/core';

@Component({
  selector: 'amanet-feedback',
  standalone: true,
  templateUrl: './feedback.component.html',
})
export class FeedbackComponent {
  loading = input(false);
  error = input('');
  empty = input(false);
  emptyTitle = input('Nothing here yet');
  emptyMessage = input('When data is available from the API, it will appear here.');
}
