import { HttpErrorResponse } from '@angular/common/http';

/** Pulls a readable message out of an API ProblemDetails / ValidationProblemDetails response. */
export function apiErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    const body = error.error as { detail?: string; title?: string; errors?: Record<string, string[]> } | null;
    if (body?.errors) {
      return Object.values(body.errors).flat().join(' ');
    }
    if (body?.detail) return body.detail;
    if (body?.title) return body.title;
    if (error.status === 0) return 'Cannot reach the server. Is the API running?';
    return `Request failed (${error.status}).`;
  }
  return 'Something went wrong.';
}
