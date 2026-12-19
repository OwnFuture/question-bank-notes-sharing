
import { HttpResponse } from '@angular/common/http';

function getFilename(
  contentDisposition: string,
  fallbackName: string,
): string {
  const encodedMatch = /filename\*\s*=\s*UTF-8''([^;]+)/i.exec(
    contentDisposition,
  );

  if (encodedMatch?.[1]) {
    try {
      return decodeURIComponent(
        encodedMatch[1].trim().replace(/^["']|["']$/g, ''),
      );
    } catch {
      // Use the regular filename or fallback if decoding fails.
    }
  }

  const regularMatch = /filename\s*=\s*"([^"]+)"|filename\s*=\s*([^;]+)/i.exec(
    contentDisposition,
  );

  const filename = regularMatch?.[1] ?? regularMatch?.[2];

  return filename?.trim() || fallbackName;
}

export function saveBlobResponse(
  response: HttpResponse<Blob>,
  fallbackName: string,
): void {
  if (!response.body) {
    throw new Error('Download response does not contain a file.');
  }

  const disposition = response.headers.get('Content-Disposition') ?? '';
  const filename = getFilename(disposition, fallbackName);

  const url = URL.createObjectURL(response.body);
  const anchor = document.createElement('a');

  anchor.href = url;
  anchor.download = filename;
  anchor.style.display = 'none';

  document.body.appendChild(anchor);
  anchor.click();
  anchor.remove();

  // Allow the browser to begin consuming the object URL before revoking it.
  window.setTimeout(() => URL.revokeObjectURL(url), 1000);
}
