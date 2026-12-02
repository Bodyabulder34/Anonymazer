
export interface UserStatistics {
    totalRequests: number;
    requestsLast30Days: number;
    lastAnonymization: string | null;
    detectedDataCounts: Record<string, number>;
}

export async function getUserStatistics(
    token: string
): Promise<UserStatistics> {
    const response = await fetch(
        'http://localhost:5149/api/Anonymization/statistics',
        {
            headers: {
                Authorization: `Bearer ${token}`,
            },
        }
    );

    if (!response.ok) {
        throw new Error('Не удалось загрузить статистику.');
    }

    return response.json();
}
