export type ResourceType = 'Question' | 'Note' | 'Solution' | 'Slide';
export type ExamType = 'ClassTest' | 'Mid' | 'Final';
export type ResourceStatus = 'Pending' | 'Approved' | 'Rejected';

export const RESOURCE_TYPES: ResourceType[] = ['Question', 'Note', 'Solution', 'Slide'];
export const EXAM_TYPES: ExamType[] = ['ClassTest', 'Mid', 'Final'];

export const TYPE_ICON: Record<ResourceType, string> = {
  Question: 'quiz',
  Note: 'description',
  Solution: 'task_alt',
  Slide: 'slideshow',
};

export const EXAM_LABEL: Record<ExamType, string> = { ClassTest: 'Class test', Mid: 'Mid', Final: 'Final' };

export function yearOptions(from = 2015): number[] {
  const now = new Date().getFullYear();
  return Array.from({ length: now - from + 1 }, (_, i) => now - i);
}

export function fileSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(0)} KB`;
  return `${(bytes / 1024 / 1024).toFixed(1)} MB`;
}
