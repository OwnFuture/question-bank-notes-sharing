import {
  ExamType,
  ResourceStatus,
  ResourceType,
} from '../catalog/catalog.models';

// MOD-01: GET /api/v1/moderation/queue
export interface QueueItemDto {
  id: string;
  courseId: string;
  courseCode: string;
  courseTitle: string;
  type: ResourceType;
  examType: ExamType | null;
  year: number;
  title: string;
  description: string | null;
  originalName: string;
  contentType: string;
  sizeBytes: number;
  uploaderName: string;
  createdAt: string;
}

// MOD-02: POST /api/v1/moderation/{id}/reject
export interface RejectRequest {
  reason: string;
}

// MOD-03: PUT /api/v1/moderation/{id}
export interface UpdateResourceRequest {
  type: ResourceType;
  examType: ExamType | null;
  year: number;
  title: string;
  description: string | null;
}

// Approve / Reject / Update response
export interface ReviewResultDto {
  id: string;
  status: ResourceStatus;
  rejectReason: string | null;
  reviewedAt: string | null;
}