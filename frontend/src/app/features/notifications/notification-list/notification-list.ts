
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

import { NotificationService } from '../../../core/notifications/notification.service';
import { AppNotification } from '../../../core/notifications/notification.models';

@Component({
  selector: 'app-notification-list',
  standalone: true,
  imports: [
    CommonModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './notification-list.html',
})
export class NotificationList implements OnInit {
  readonly notifications = inject(NotificationService);

  private readonly router = inject(Router);

  readonly loading = signal(false);
  readonly errorMessage = signal('');
  readonly actionError = signal('');
  readonly page = signal(1);
  readonly pageSize = 20;
  readonly busyNotificationId = signal<string | null>(null);

  get hasNextPage(): boolean {
    return this.page() * this.pageSize < this.notifications.total();
  }

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {
    if (this.loading()) return;

    this.loading.set(true);
    this.errorMessage.set('');
    this.actionError.set('');

    this.notifications.refresh(this.page(), this.pageSize).subscribe({
      next: () => {
        this.loading.set(false);
      },
      error: (error) => {
        this.loading.set(false);
        this.errorMessage.set(
          error?.error?.detail ??
          error?.error?.title ??
          'Unable to load notifications. Please try again.',
        );
      },
    });
  }

  markAsRead(notification: AppNotification): void {
    if (notification.isRead || this.busyNotificationId()) return;

    this.busyNotificationId.set(notification.id);
    this.actionError.set('');

    this.notifications.markRead(notification.id).subscribe({
      next: () => {
        this.busyNotificationId.set(null);
      },
      error: (error) => {
        this.busyNotificationId.set(null);
        this.actionError.set(
          error?.error?.detail ??
          error?.error?.title ??
          'Unable to mark notification as read.',
        );
      },
    });
  }

  openNotification(notification: AppNotification): void {
    if (!notification.resourceId) return;

    if (notification.isRead) {
      this.openResource(notification.resourceId);
      return;
    }

    if (this.busyNotificationId()) return;

    this.busyNotificationId.set(notification.id);
    this.actionError.set('');

    this.notifications.markRead(notification.id).subscribe({
      next: () => {
        this.busyNotificationId.set(null);
        this.openResource(notification.resourceId!);
      },
      error: (error) => {
        this.busyNotificationId.set(null);
        this.actionError.set(
          error?.error?.detail ??
          error?.error?.title ??
          'Unable to mark notification as read.',
        );
      },
    });
  }

  previousPage(): void {
    if (this.page() <= 1 || this.loading()) return;

    this.page.update((current) => current - 1);
    this.loadNotifications();
  }

  nextPage(): void {
    if (!this.hasNextPage || this.loading()) return;

    this.page.update((current) => current + 1);
    this.loadNotifications();
  }

  private openResource(resourceId: string): void {
    void this.router.navigate(['/resources', resourceId]);
  }
}
