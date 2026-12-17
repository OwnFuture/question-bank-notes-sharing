
import { HttpClient, HttpParams } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { Observable, map, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { PagedResult } from '../../features/catalog/catalog.models';
import { AppNotification } from './notification.models';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${environment.apiUrl}/notifications`;

  readonly items = signal<AppNotification[]>([]);
  readonly total = signal(0);

  readonly unreadCount = computed(
    () => this.items().filter((notification) => !notification.isRead).length,
  );

  refresh(page = 1, pageSize = 20): Observable<AppNotification[]> {
    const params = new HttpParams()
      .set('page', page)
      .set('pageSize', pageSize);

    return this.http
      .get<PagedResult<AppNotification>>(this.baseUrl, { params })
      .pipe(
        tap((response) => {
          this.items.set(response.items);
          this.total.set(response.total);
        }),
        map((response) => response.items),
      );
  }

  markRead(id: string): Observable<void> {
    return this.http
      .put<void>(`${this.baseUrl}/${id}/read`, {})
      .pipe(
        tap(() => {
          this.items.update((notifications) =>
            notifications.map((notification) =>
              notification.id === id
                ? { ...notification, isRead: true }
                : notification,
            ),
          );
        }),
      );
  }
}
