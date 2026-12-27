[1mdiff --git a/frontend/src/pages/DetectorSettingsPage.css b/frontend/src/pages/DetectorSettingsPage.css[m
[1mindex 46800d1..7ecf2bc 100644[m
[1m--- a/frontend/src/pages/DetectorSettingsPage.css[m
[1m+++ b/frontend/src/pages/DetectorSettingsPage.css[m
[36m@@ -1,2 +1,242 @@[m
[31m-﻿body {[m
[32m+[m[32m﻿[m
[32m+[m[32m.detector-settings-page {[m
[32m+[m[32m    min-height: calc(100vh - 70px);[m
[32m+[m[32m    padding: 55px 24px 70px;[m
[32m+[m[32m    background: #FCFFFF;[m
[32m+[m[32m    color: #183642;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-settings-container {[m
[32m+[m[32m    width: 100%;[m
[32m+[m[32m    max-width: 1000px;[m
[32m+[m[32m    margin: 0 auto;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m/* Заголовок */[m
[32m+[m[32m.detector-settings-heading {[m
[32m+[m[32m    margin-bottom: 32px;[m
[32m+[m[32m    text-align: center;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m    .detector-settings-heading h1 {[m
[32m+[m[32m        margin: 0 0 14px;[m
[32m+[m[32m        color: #0593C6;[m
[32m+[m[32m        font-size: 34px;[m
[32m+[m[32m        font-weight: 700;[m
[32m+[m[32m        line-height: 1.25;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-settings-heading p {[m
[32m+[m[32m        max-width: 650px;[m
[32m+[m[32m        margin: 0 auto;[m
[32m+[m[32m        color: #607D87;[m
[32m+[m[32m        font-size: 16px;[m
[32m+[m[32m        line-height: 1.6;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m/* Основная карточка */[m
[32m+[m[32m.detector-settings-card {[m
[32m+[m[32m    padding: 30px;[m
[32m+[m[32m    background: #FFFFFF;[m
[32m+[m[32m    border: 1px solid #DCEBF0;[m
[32m+[m[32m    border-radius: 18px;[m
[32m+[m[32m    box-shadow: 0 8px 30px rgba(5, 147, 198, 0.07);[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m/* Список детекторов */[m
[32m+[m[32m.detector-settings-list {[m
[32m+[m[32m    display: grid;[m
[32m+[m[32m    grid-template-columns: repeat(2, minmax(0, 1fr));[m
[32m+[m[32m    gap: 14px;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-setting-item {[m
[32m+[m[32m    display: flex;[m
[32m+[m[32m    align-items: center;[m
[32m+[m[32m    justify-content: space-between;[m
[32m+[m[32m    gap: 16px;[m
[32m+[m[32m    min-height: 90px;[m
[32m+[m[32m    padding: 17px 20px;[m
[32m+[m[32m    background: #F5FAFC;[m
[32m+[m[32m    border: 1px solid #E1EDF1;[m
[32m+[m[32m    border-radius: 12px;[m
[32m+[m[32m    cursor: pointer;[m
[32m+[m[32m    transition: border-color 0.2s, background 0.2s, box-shadow 0.2s;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m    .detector-setting-item:hover {[m
[32m+[m[32m        background: #F0F9FC;[m
[32m+[m[32m        border-color: #A6D7E7;[m
[32m+[m[32m        box-shadow: 0 3px 12px rgba(5, 147, 198, 0.06);[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m.detector-setting-info {[m
[32m+[m[32m    display: flex;[m
[32m+[m[32m    flex-direction: column;[m
[32m+[m[32m    gap: 7px;[m
[32m+[m[32m    min-width: 0;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-setting-name {[m
[32m+[m[32m    color: #183642;[m
[32m+[m[32m    font-size: 16px;[m
[32m+[m[32m    font-weight: 700;[m
[32m+[m[32m    line-height: 1.4;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-setting-description {[m
[32m+[m[32m    color: #718892;[m
[32m+[m[32m    font-size: 13px;[m
[32m+[m[32m    line-height: 1.5;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m/* Переключатели */[m
[32m+[m[32m.detector-setting-item input[type="checkbox"] {[m
[32m+[m[32m    appearance: none;[m
[32m+[m[32m    -webkit-appearance: none;[m
[32m+[m[32m    position: relative;[m
[32m+[m[32m    flex-shrink: 0;[m
[32m+[m[32m    width: 46px;[m
[32m+[m[32m    height: 26px;[m
[32m+[m[32m    margin: 0;[m
[32m+[m[32m    border: 1px solid #C8D9DF;[m
[32m+[m[32m    border-radius: 20px;[m
[32m+[m[32m    background: #DCE7EB;[m
[32m+[m[32m    cursor: pointer;[m
[32m+[m[32m    transition: background 0.2s, border-color 0.2s;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m    .detector-setting-item input[type="checkbox"]::before {[m
[32m+[m[32m        content: "";[m
[32m+[m[32m        position: absolute;[m
[32m+[m[32m        top: 3px;[m
[32m+[m[32m        left: 3px;[m
[32m+[m[32m        width: 18px;[m
[32m+[m[32m        height: 18px;[m
[32m+[m[32m        border-radius: 50%;[m
[32m+[m[32m        background: #FFFFFF;[m
[32m+[m[32m        box-shadow: 0 1px 4px rgba(0, 0, 0, 0.18);[m
[32m+[m[32m        transition: transform 0.2s;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-setting-item input[type="checkbox"]:checked {[m
[32m+[m[32m        background: #0593C6;[m
[32m+[m[32m        border-color: #0593C6;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m        .detector-setting-item input[type="checkbox"]:checked::before {[m
[32m+[m[32m            transform: translateX(20px);[m
[32m+[m[32m        }[m
[32m+[m
[32m+[m[32m    .detector-setting-item input[type="checkbox"]:focus-visible {[m
[32m+[m[32m        outline: 3px solid rgba(5, 147, 198, 0.25);[m
[32m+[m[32m        outline-offset: 3px;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-setting-item input[type="checkbox"]:disabled {[m
[32m+[m[32m        cursor: not-allowed;[m
[32m+[m[32m        opacity: 0.55;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m/* Нижняя панель */[m
[32m+[m[32m.detector-settings-footer {[m
[32m+[m[32m    display: flex;[m
[32m+[m[32m    align-items: center;[m
[32m+[m[32m    justify-content: space-between;[m
[32m+[m[32m    gap: 20px;[m
[32m+[m[32m    margin-top: 28px;[m
[32m+[m[32m    padding-top: 24px;[m
[32m+[m[32m    border-top: 1px solid #E4EEF1;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m    .detector-settings-footer span {[m
[32m+[m[32m        display: inline-flex;[m
[32m+[m[32m        align-items: center;[m
[32m+[m[32m        padding: 10px 15px;[m
[32m+[m[32m        border-radius: 9px;[m
[32m+[m[32m        background: #F0F9FC;[m
[32m+[m[32m        color: #35758B;[m
[32m+[m[32m        font-size: 14px;[m
[32m+[m[32m        font-weight: 600;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-settings-footer button {[m
[32m+[m[32m        min-width: 210px;[m
[32m+[m[32m        padding: 13px 22px;[m
[32m+[m[32m        border: none;[m
[32m+[m[32m        border-radius: 9px;[m
[32m+[m[32m        background: #0593C6;[m
[32m+[m[32m        color: #FFFFFF;[m
[32m+[m[32m        font-size: 15px;[m
[32m+[m[32m        font-weight: 600;[m
[32m+[m[32m        cursor: pointer;[m
[32m+[m[32m        transition: background 0.2s, transform 0.2s;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m        .detector-settings-footer button:hover:not(:disabled) {[m
[32m+[m[32m            background: #047BA7;[m
[32m+[m[32m            transform: translateY(-1px);[m
[32m+[m[32m        }[m
[32m+[m
[32m+[m[32m        .detector-settings-footer button:disabled {[m
[32m+[m[32m            cursor: not-allowed;[m
[32m+[m[32m            opacity: 0.6;[m
[32m+[m[32m        }[m
[32m+[m
[32m+[m[32m/* Сообщения */[m
[32m+[m[32m.detector-settings-status,[m
[32m+[m[32m.detector-settings-error {[m
[32m+[m[32m    margin-top: 20px;[m
[32m+[m[32m    padding: 15px 18px;[m
[32m+[m[32m    border-radius: 10px;[m
[32m+[m[32m    font-size: 14px;[m
[32m+[m[32m    line-height: 1.5;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-settings-status {[m
[32m+[m[32m    border: 1px solid #CDE9F2;[m
[32m+[m[32m    background: #F0F9FC;[m
[32m+[m[32m    color: #047BA7;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m.detector-settings-error {[m
[32m+[m[32m    border: 1px solid #F3C7DC;[m
[32m+[m[32m    background: #FFF0F6;[m
[32m+[m[32m    color: #B52D78;[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m/* Адаптация под планшеты и телефоны */[m
[32m+[m[32m@media (max-width: 700px) {[m
[32m+[m[32m    .detector-settings-page {[m
[32m+[m[32m        padding: 35px 16px 45px;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-settings-heading h1 {[m
[32m+[m[32m        font-size: 28px;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-settings-card {[m
[32m+[m[32m        padding: 20px;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-settings-list {[m
[32m+[m[32m        grid-template-columns: 1fr;[m
[32m+[m[32m        gap: 10px;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m    .detector-setting-item {[m
[32m+[m[32m        min-height: 80px;[m
[32m+[m[32m        padding: 15px;[m
[32m+[m[32m    }[m
[32m+[m[32m}[m
[32m+[m
[32m+[m[32m@media (max-width: 450px) {[m
[32m+[m[32m    .detector-settings-footer {[m
[32m+[m[32m        align-items: stretch;[m
[32m+[m[32m        flex-direction: column;[m
[32m+[m[32m    }[m
[32m+[m
[32m+[m[32m        .detector-settings-footer button {[m
[32m+[m[32m            width: 100%;[m
[32m+[m[32m        }[m
 }[m
