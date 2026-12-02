
import { useState, type FormEvent, type ChangeEvent } from 'react';
import { useAuth } from '../context/AuthContext';

import {
    anonymizeText,
    anonymizeDocx,
    createAsyncAnonymization,
    getAsyncJobStatus,
} from '../services/anonymizationService';

import './AnonymizationPage.css';

type ProcessingMode = 'sync' | 'async';

function AnonymizationPage() {
    const { token } = useAuth();

    const [text, setText] = useState('');
    const [result, setResult] = useState('');
    const [mode, setMode] = useState<ProcessingMode>('sync');

    const [loading, setLoading] = useState(false);
    const [status, setStatus] = useState('');
    const [error, setError] = useState('');

    const [docxFile, setDocxFile] = useState<File | null>(null);
    const [docxLoading, setDocxLoading] = useState(false);
    const [docxStatus, setDocxStatus] = useState('');
    const [docxError, setDocxError] = useState('');

    async function handleSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if (!token || !text.trim()) return;

        setLoading(true);
        setError('');
        setResult('');
        setStatus('');

        try {
            if (mode === 'sync') {
                const response = await anonymizeText(text, token);

                setResult(response.anonymizedText);
                setStatus('Обработка успешно завершена.');
            } else {
                const job = await createAsyncAnonymization(text, token);

                if (!job.jobId) {
                    throw new Error('Сервер не вернул идентификатор задачи.');
                }

                setStatus('Задача отправлена в очередь. Ожидаем результат...');

                let completed = false;

                for (let attempt = 0; attempt < 60; attempt++) {
                    await new Promise(resolve => setTimeout(resolve, 2000));

                    const jobStatus = await getAsyncJobStatus(job.jobId, token);
                    const currentStatus = String(jobStatus.status).toLowerCase();

                    if (currentStatus === 'completed') {
                        setResult(jobStatus.anonymizedText || '');
                        setStatus('Асинхронная обработка успешно завершена.');
                        completed = true;
                        break;
                    }

                    if (currentStatus === 'failed') {
                        throw new Error(
                            jobStatus.errorMessage || 'Не удалось обработать задачу.'
                        );
                    }

                    setStatus(`Статус задачи: ${jobStatus.status}`);
                }

                if (!completed) {
                    throw new Error(
                        'Время ожидания результата истекло. Проверьте задачу позже.'
                    );
                }
            }
        } catch (err) {
            setError(
                err instanceof Error
                    ? err.message
                    : 'Произошла ошибка при анонимизации.'
            );
        } finally {
            setLoading(false);
        }
    }

    function handleFileChange(event: ChangeEvent<HTMLInputElement>) {
        const file = event.target.files?.[0];

        setDocxError('');
        setDocxStatus('');

        if (!file) {
            setDocxFile(null);
            return;
        }

        if (!file.name.toLowerCase().endsWith('.docx')) {
            setDocxFile(null);
            setDocxError('Выберите файл с расширением .docx.');
            event.target.value = '';
            return;
        }

        if (file.size > 10 * 1024 * 1024) {
            setDocxFile(null);
            setDocxError('Размер файла не должен превышать 10 МБ.');
            event.target.value = '';
            return;
        }

        setDocxFile(file);
    }

    async function handleDocxSubmit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();

        if (!token || !docxFile) return;

        setDocxLoading(true);
        setDocxError('');
        setDocxStatus('');

        try {
            const blob = await anonymizeDocx(docxFile, token);

            const url = URL.createObjectURL(blob);
            const link = document.createElement('a');

            link.href = url;
            link.download = `anonymized-${docxFile.name}`;

            document.body.appendChild(link);
            link.click();
            link.remove();

            window.setTimeout(() => URL.revokeObjectURL(url), 1000);

            setDocxStatus('Документ успешно обработан и скачан.');
        } catch (err) {
            setDocxError(
                err instanceof Error
                    ? err.message
                    : 'Не удалось обработать Word-документ.'
            );
        } finally {
            setDocxLoading(false);
        }
    }

    async function copyResult() {
        try {
            await navigator.clipboard.writeText(result);
            setStatus('Результат скопирован.');
        } catch {
            setError('Не удалось скопировать результат.');
        }
    }

    return (
        <div className="anonymization-page">
            <div className="anonymization-container">

                <div className="anonymization-heading">
                    <h1>Анонимизация данных</h1>
                    <p>
                        Обнаруживайте и скрывайте конфиденциальные данные
                        в тексте и документах Word.
                    </p>
                </div>

                {/* Анонимизация обычного текста */}
                <form onSubmit={handleSubmit} className="anonymization-form">

                    <h2>Анонимизация текста</h2>

                    <label>Режим обработки</label>

                    <div className="processing-modes">
                        <button
                            type="button"
                            className={mode === 'sync' ? 'mode-button active' : 'mode-button'}
                            onClick={() => setMode('sync')}
                            disabled={loading || docxLoading}
                        >
                            Обычная обработка
                        </button>

                        <button
                            type="button"
                            className={mode === 'async' ? 'mode-button active' : 'mode-button'}
                            onClick={() => setMode('async')}
                            disabled={loading || docxLoading}
                        >
                            Через RabbitMQ
                        </button>
                    </div>

                    <label htmlFor="source-text">Исходный текст</label>

                    <textarea
                        id="source-text"
                        value={text}
                        onChange={(event) => setText(event.target.value)}
                        placeholder="Введите текст для анонимизации..."
                        rows={9}
                        required
                        disabled={loading || docxLoading}
                    />

                    <button
                        type="submit"
                        className="anonymize-button"
                        disabled={loading || docxLoading || !text.trim()}
                    >
                        {loading
                            ? 'Обработка...'
                            : mode === 'sync'
                                ? 'Анонимизировать'
                                : 'Отправить в очередь'}
                    </button>
                </form>

                {status && (
                    <div className="anonymization-status">
                        {status}
                    </div>
                )}

                {error && (
                    <div className="anonymization-error">
                        {error}
                    </div>
                )}

                {result && (
                    <div className="result-section">
                        <div className="result-heading">
                            <h2>Результат</h2>

                            <button type="button" onClick={copyResult}>
                                Копировать
                            </button>
                        </div>

                        <div className="result-content">
                            {result}
                        </div>
                    </div>
                )}

                {/* Анонимизация Word-документа */}
                <form
                    onSubmit={handleDocxSubmit}
                    className="anonymization-form docx-form"
                >
                    <h2>Анонимизация Word-документа</h2>

                    <p>
                        Загрузите документ в формате DOCX.
                        Система обнаружит конфиденциальные данные,
                        заменит их и вернёт обработанный файл.
                    </p>

                    <label htmlFor="docx-file">
                        Выберите документ Word
                    </label>

                    <input
                        id="docx-file"
                        type="file"
                        accept=".docx"
                        onChange={handleFileChange}
                        disabled={loading || docxLoading}
                    />

                    {docxFile && (
                        <div className="selected-file">
                            Выбран файл: <strong>{docxFile.name}</strong>
                            <span>
                                ({(docxFile.size / 1024 / 1024).toFixed(2)} МБ)
                            </span>
                        </div>
                    )}

                    <button
                        type="submit"
                        className="anonymize-button"
                        disabled={
                            !docxFile ||
                            loading ||
                            docxLoading
                        }
                    >
                        {docxLoading
                            ? 'Обработка документа...'
                            : 'Анонимизировать Word-файл'}
                    </button>

                    {docxStatus && (
                        <div className="anonymization-status">
                            {docxStatus}
                        </div>
                    )}

                    {docxError && (
                        <div className="anonymization-error">
                            {docxError}
                        </div>
                    )}
                </form>

            </div>
        </div>
    );
}

export default AnonymizationPage;
