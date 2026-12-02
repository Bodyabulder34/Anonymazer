import API_URL from './api';

export interface AnonymizationResult {
  originalText: string;
  anonymizedText: string;
  emailsFound: number;
  phonesFound: number;
  passportsFound: number;
}

export async function anonymizeText(text: string, token: string) {
  const response = await fetch(`${API_URL}/Anonymization`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify({ text }),
  });

  const result = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      result?.message || 'Не удалось анонимизировать текст.'
    );
  }

  return result as AnonymizationResult;
}
export async function createAsyncAnonymization(
  text: string,
  token: string
) {
  const response = await fetch(`${API_URL}/Anonymization/async`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Authorization: `Bearer ${token}`,
    },
    body: JSON.stringify({ text }),
  });

  const result = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      result?.message || 'Не удалось отправить задачу на обработку.'
    );
  }

  return result;
}
export async function getAsyncJobStatus(
  jobId: string,
  token: string
) {
  const response = await fetch(
    `${API_URL}/Anonymization/jobs/${jobId}`,
    {
      method: 'GET',
      headers: {
        Authorization: `Bearer ${token}`,
      },
    }
  );

  const result = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      result?.message || 'Не удалось получить статус задачи.'
    );
  }

  return result;
}

export async function anonymizeDocx(file: File, token: string): Promise<Blob> {
    const formData = new FormData();
    formData.append('file', file);

    const response = await fetch(`${API_URL}/Anonymization/docx`, {
        method: 'POST',
        headers: {
            Authorization: `Bearer ${token}`,
        },
        body: formData,
    });

    if (!response.ok) {
        const error = await response.json().catch(() => null);

        throw new Error(
            error?.error || error?.message || 'Не удалось обработать Word-файл.'
        );
    }

    return await response.blob();
}
