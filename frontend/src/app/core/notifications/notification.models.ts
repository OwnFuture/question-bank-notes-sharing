export interface AppNotification {
  id: string;
  title: string;
  body: string;
  resourceId: string | null;
  isRead: boolean;
  createdAt: string;
}
