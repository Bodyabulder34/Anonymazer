
import API_URL from './api';

export interface DetectorSettings {
    enabledDetectors: string[];
}

export async function getDetectorSettings(
    token: string
): Promise<DetectorSettings> {
    const response = await fetch(`${API_URL}/DetectorSettings`, {
        method: 'GET',
        headers: {
            Authorization: `Bearer ${token}`,
        },
    });

    const result = await response.json().catch(() => null);

    if (!response.ok) {
        throw new Error(
            result?.error || result?.message || 'Не удалось получить настройки детекторов.'
        );
    }

    return result as DetectorSettings;
}

export async function updateDetectorSettings(
    enabledDetectors: string[],
    token: string
): Promise<DetectorSettings> {
    const response = await fetch(`${API_URL}/DetectorSettings`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
            Authorization: `Bearer ${token}`,
        },
        body: JSON.stringify({ enabledDetectors }),
    });

    const result = await response.json().catch(() => null);

    if (!response.ok) {
        throw new Error(
            result?.error || result?.message || 'Не удалось сохранить настройки детекторов.'
        );
    }

    return result as DetectorSettings;
}
