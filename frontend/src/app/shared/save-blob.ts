import { HttpResponse } from '@angular/common/http';

/**
 * Downloads need the Authorization header, so a plain <a href> does not work.
 * Fetch the file as a Blob, then hand it to the browser with a temporary link.
 */
export function saveBlobResponse(response: HttpResponse<Blob>, fallbackName: string): void {
  const disposition = response.headers.get('Content-Disposition') ?? '';
  const match = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(disposition);
  const name = match ? decodeURIComponent(match[1]) : fallbackName;

  const url = URL.createObjectURL(response.body!);
  const a = document.createElement('a');
  a.href = url;
  a.download = name;
  a.click();
  URL.revokeObjectURL(url);
}
