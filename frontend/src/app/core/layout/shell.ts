import { BreakpointObserver } from '@angular/cdk/layout';
import { Component, computed, inject, OnInit } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { MatBadgeModule } from '@angular/material/badge';
import { MatButtonModule } from '@angular/material/button';
import { MatDividerModule } from '@angular/material/divider';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatTabsModule } from '@angular/material/tabs';
import { MatToolbarModule } from '@angular/material/toolbar';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { map } from 'rxjs';
import { Role } from '../auth/auth.models';
import { AuthService } from '../auth/auth.service';
import { NotificationService } from '../notifications/notification.service';

interface NavItem {
  label: string;
  /** Shorter label for the phone bottom bar. */
  short?: string;
  icon: string;
  link: string;
  roles: Role[];
}

const NAV: NavItem[] = [
  { label: 'Home', icon: 'home', link: '/', roles: ['Student', 'Moderator', 'Admin'] },
  { label: 'Search', icon: 'search', link: '/resources/search', roles: ['Student', 'Moderator', 'Admin'] },
  { label: 'Review queue', short: 'Review', icon: 'fact_check', link: '/moderation', roles: ['Moderator', 'Admin'] },
  { label: 'Courses', icon: 'school', link: '/admin/catalog', roles: ['Admin'] },
  { label: 'Moderators', icon: 'shield_person', link: '/admin/moderators', roles: ['Admin'] },
  { label: 'Upload', icon: 'upload_file', link: '/resources/upload', roles: ['Student', 'Moderator', 'Admin'] },
  { label: 'My uploads', icon: 'folder_shared', link: '/resources/mine', roles: ['Student', 'Moderator', 'Admin'] },
  { label: 'Notifications', icon: 'notifications', link: '/notifications', roles: ['Student', 'Moderator', 'Admin'] },
];

@Component({
  selector: 'app-shell',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatBadgeModule,
    MatDividerModule,
    MatTabsModule,
  ],
  templateUrl: './shell.html',
  styleUrl: './shell.scss',
})
export class Shell implements OnInit {
  protected readonly auth = inject(AuthService);
  protected readonly notifications = inject(NotificationService);

  protected readonly isMobile = toSignal(
    inject(BreakpointObserver).observe('(max-width: 800px)').pipe(map((r) => r.matches)),
    { initialValue: false },
  );

  protected readonly nav = computed(() => {
    const role = this.auth.role();
    return NAV.filter((item) => role !== null && item.roles.includes(role));
  });

  /** Phone bottom bar: the first four pages of the role (notifications live on the toolbar bell). */
  protected readonly bottomNav = computed(() => this.nav().filter((item) => item.link !== '/notifications').slice(0, 4));

  ngOnInit(): void {
    this.notifications.refresh().subscribe({ error: () => undefined });
  }
}
