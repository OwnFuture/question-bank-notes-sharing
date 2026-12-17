
import { Role } from '../../core/auth/auth.models';
import { PagedResult } from '../catalog/catalog.models';

// GET /api/v1/admin/users
// Admin user search result
export interface AdminUserDto {
  id: string;
  name: string;
  email: string;
  rollNo: string;
  batch: string;
  role: Role;
}

// Assigned course information
export interface ModeratorCourseDto {
  id: string;
  code: string;
  title: string;
}

// GET /api/v1/admin/moderators
// PUT /api/v1/admin/moderators/{userId}/courses
export interface ModeratorDto {
  userId: string;
  name: string;
  email: string;
  rollNo: string;
  batch: string;
  courses: ModeratorCourseDto[];
}

// PUT /api/v1/admin/moderators/{userId}/courses
// Complete course assignment update request
export interface SetModeratorCoursesRequest {
  courseIds: string[];
}

// GET /api/v1/admin/users response
export type AdminUsersResponse = PagedResult<AdminUserDto>;

// GET /api/v1/admin/moderators response
export type ModeratorsResponse = ModeratorDto[];
