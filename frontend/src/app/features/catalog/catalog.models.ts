// ---------- GET /catalog (CAT-02) ----------

export interface CourseSummary {
  id: string;
  code: string;
  title: string;
}

export interface SemesterNode {
  id: string;
  number: number;
  name: string;
  courses: CourseSummary[];
}

// ---------- GET /courses/{id} ----------

export interface CourseDetail {
  id: string;
  semesterId: string;
  semesterNumber: number;
  code: string;
  title: string;
  resourceCount: number;
  followerCount: number;
  isFollowing: boolean;
}

// ---------- Admin: semester (CAT-01) ----------

export interface CreateSemesterRequest {
  number: number;
  name: string;
}

export interface UpdateSemesterRequest {
  number: number;
  name: string;
}

export interface Semester {
  id: string;
  number: number;
  name: string;
}

// ---------- Admin: course (CAT-01) ----------

export interface CreateCourseRequest {
  semesterId: string;
  code: string;
  title: string;
}

export interface UpdateCourseRequest {
  semesterId: string;
  code: string;
  title: string;
}

export interface Course {
  id: string;
  semesterId: string;
  code: string;
  title: string;
}

// ---------- Shared pagination ----------

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
}

// ---------- Resource list ----------

export interface ResourceListItem {
  id: string;
  courseId: string;
  courseCode: string;
  courseTitle: string;
  type: ResourceType;
  examType: ExamType | null;
  year: number;
  title: string;
  upvoteCount: number;
  downloadCount: number;
  createdAt: string;
}

// ---------- Popular resources (VOTE-02) ----------

export interface PopularResource {
  resource: ResourceListItem;
  popularityScore: number;
}

// ---------- Followed courses (FOL-01) ----------

export interface FollowedCourse {
  courseId: string;
  courseCode: string;
  courseTitle: string;
  followedAt: string;
}

// ---------- Resource and Exam Types ----------

export enum ResourceType {
  Question = 1,
  Note = 2,
  Solution = 3,
  Slide = 4
}

export enum ExamType {
  ClassTest = 1,
  Mid = 2,
  Final = 3
}

// ---------- Resource Status ----------

export enum ResourceStatus {
  Pending = 1,
  Approved = 2,
  Rejected = 3,
}

// ---------- My Uploads (UP-04) ----------

export interface MyResourceDto {
  id: string;
  courseCode: string;
  type: ResourceType;
  examType: ExamType | null;
  year: number;
  title: string;
  status: ResourceStatus;
  rejectReason: string | null;
  createdAt: string;
  reviewedAt: string | null;
}