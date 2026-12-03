
import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';

import {
    getDetectorSettings,
    updateDetectorSettings,
} from '../services/detectorSettingsService';

import './DetectorSettingsPage.css';

const detectors = [
    { id: 'EMAIL', name: 'Email', description: 'Адреса электронной почты' },
    { id: 'PHONE', name: 'Телефон', description: 'Номера телефонов' },
    { id: 'PASSPORT', name: 'Паспорт', description: 'Паспортные данные' },
    { id: 'SNILS', name: 'СНИЛС', description: 'Номера СНИЛС' },
    { id: 'INN', name: 'ИНН', description: 'Идентификационные номера налогоплательщика' },
    { id: 'FULL_NAME', name: 'ФИО', description: 'Фамилия, имя и отчество' },
    { id: 'BANK_CARD', name: 'Банковская карта', description: 'Номера банковских карт' },
];

function DetectorSettingsPage() {
    const { token } = useAuth();

    const [enabledDetectors, setEnabledDetectors] = useState<string[]>([]);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState('');
    const [status, setStatus] = useState('');

    useEffect(() => {
        let active = true;

        async function loadSettings() {
            if (!token) {
                setError('Необходимо авторизоваться.');
                setLoading(false);
                return;
            }

            try {
                const settings = await getDetectorSettings(token);

                if (active) {
                    setEnabledDetectors(settings.enabledDetectors);
                }
            } catch (err) {
                if (active) {
                    setError(
                        err instanceof Error
                            ? err.message
                            : 'Не удалось загрузить настройки.'
                    );
                }
            } finally {
                if (active) {
                    setLoading(false);
                }
            }
        }

        loadSettings();

        return () => {
            active = false;
        };
    }, [token]);

    function handleToggle(detectorId: string, checked: boolean) {
        setEnabledDetectors((previous) =>
            checked
                ? [...previous, detectorId]
                : previous.filter((id) => id !== detectorId)
        );

        setStatus('');
        setError('');
    }

    async function handleSave() {
        if (!token) {
            setError('Необходимо авторизоваться.');
            return;
        }

        setSaving(true);
        setError('');
        setStatus('');

        try {
            const settings = await updateDetectorSettings(
                enabledDetectors,
                token
            );

            setEnabledDetectors(settings.enabledDetectors);
            setStatus('Настройки успешно сохранены.');
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : 'Не удалось сохранить настройки.'
            );
        } finally {
            setSaving(false);
        }
    }

    if (loading) {
        return (
            <div className="detector-settings-page">
                <div className="detector-settings-container">
                    <p>Загрузка настроек...</p>
                </div>
            </div>
        );
    }

    return (
        <div className="detector-settings-page">
            <div className="detector-settings-container">

                <div className="detector-settings-heading">
                    <h1>Настройки детекторов</h1>
                    <p>
                        Выберите типы конфиденциальных данных,
                        которые система будет обнаруживать и анонимизировать.
                    </p>
                </div>

                <div className="detector-settings-card">
                    <div className="detector-settings-list">
                        {detectors.map((detector) => (
                            <label
                                className="detector-setting-item"
                                key={detector.id}
                            >
                                <div className="detector-setting-info">
                                    <span className="detector-setting-name">
                                        {detector.name}
                                    </span>

                                    <span className="detector-setting-description">
                                        {detector.description}
                                    </span>
                                </div>

                                <input
                                    type="checkbox"
                                    checked={enabledDetectors.includes(detector.id)}
                                    onChange={(event) =>
                                        handleToggle(detector.id, event.target.checked)
                                    }
                                    disabled={saving}
                                />
                            </label>
                        ))}
                    </div>

                    <div className="detector-settings-footer">
                        <span>
                            Включено: {enabledDetectors.length} из {detectors.length}
                        </span>

                        <button
                            type="button"
                            onClick={handleSave}
                            disabled={saving}
                        >
                            {saving ? 'Сохранение...' : 'Сохранить настройки'}
                        </button>
                    </div>
                </div>

                {status && (
                    <div className="detector-settings-status">
                        {status}
                    </div>
                )}

                {error && (
                    <div className="detector-settings-error">
                        {error}
                    </div>
                )}

            </div>
        </div>
    );
}

export default DetectorSettingsPage;
