import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Observable, of } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AppNotification } from './notification.models';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/notifications`;

  readonly items = signal<AppNotification[]>([]);
  readonly unreadCount = computed(() => this.items().filter((n) => !n.isRead).length);

  /** Called by the layout. TODO (NOTI-01): GET /notifications and store the result in items. */
  refresh(): Observable<AppNotification[]> {
    return of([]);
  }

  // TODO: markRead(id) -> PUT /notifications/{id}/read
}
