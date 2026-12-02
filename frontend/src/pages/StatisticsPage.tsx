
import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import {
    getUserStatistics,
    type UserStatistics,
} from '../services/statisticsService';

import './StatisticsPage.css';

function StatisticsPage() {
    const { token } = useAuth();

    const [statistics, setStatistics] = useState<UserStatistics | null>(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState('');

    useEffect(() => {
        if (!token) return;

        let cancelled = false;

        async function loadStatistics() {
            setLoading(true);
            setError('');

            try {
                const data = await getUserStatistics(token!);

                if (!cancelled) {
                    setStatistics(data);
                }
            } catch (err) {
                if (!cancelled) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : 'Не удалось загрузить статистику.'
                    );
                }
            } finally {
                if (!cancelled) setLoading(false);
            }
        }

        loadStatistics();

        return () => {
            cancelled = true;
        };
    }, [token]);

    function formatDate(date: string | null) {
        if (!date) return 'Пока нет операций';

        return new Date(date).toLocaleString('ru-RU', {
            dateStyle: 'medium',
            timeStyle: 'short',
        });
    }

    return (
        <div className="statistics-page">
            <div className="statistics-container">
                <div className="statistics-heading">
                    <h1>Моя статистика</h1>
                    <p>Обзор вашей активности в Anonymazer.</p>
                </div>

                {loading && (
                    <div className="statistics-message">
                        Загрузка статистики...
                    </div>
                )}

                {error && (
                    <div className="statistics-error">
                        {error}
                    </div>
                )}

                {!loading && !error && statistics && (
                    <>
                        <div className="statistics-cards">
                            <article className="statistics-card">
                                <span>Всего операций</span>
                                <strong>{statistics.totalRequests}</strong>
                            </article>

                            <article className="statistics-card">
                                <span>За последние 30 дней</span>
                                <strong>{statistics.requestsLast30Days}</strong>
                            </article>

                            <article className="statistics-card">
                                <span>Последняя операция</span>
                                <strong className="statistics-date">
                                    {formatDate(statistics.lastAnonymization)}
                                </strong>
                            </article>
                        </div>

                        <section className="statistics-detected">
                            <h2>Обнаруженные данные</h2>

                            {Object.keys(statistics.detectedDataCounts).length === 0 ? (
                                <p>Пока нет обнаруженных данных.</p>
                            ) : (
                                <div className="statistics-detected-list">
                                    {Object.entries(statistics.detectedDataCounts).map(
                                        ([name, count]) => (
                                            <div className="statistics-detected-item" key={name}>
                                                <span>{name}</span>
                                                <strong>{count}</strong>
                                            </div>
                                        )
                                    )}
                                </div>
                            )}
                        </section>
                    </>
                )}
            </div>
        </div>
    );
}

export default StatisticsPage;
