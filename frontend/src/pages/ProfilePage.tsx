import { useAuth } from '../context/AuthContext';
import './ProfilePage.css';

function ProfilePage() {
    const { user } = useAuth();

    if (!user) {
        return null;
    }

    return (
        <div className="profile-page">
            <div className="profile-container">
                <div className="profile-heading">
                    <h1>Мой профиль</h1>
                    <p>Информация о вашей учётной записи.</p>
                </div>

                <section className="profile-card">
                    <div className="profile-avatar">
                        {user.username.charAt(0).toUpperCase()}
                    </div>

                    <div className="profile-info">
                        <h2>{user.username}</h2>
                        <p>Пользователь Anonymazer</p>
                    </div>

                    <div className="profile-details">
                        <div className="profile-detail">
                            <span>Имя пользователя</span>
                            <strong>{user.username}</strong>
                        </div>

                        <div className="profile-detail">
                            <span>Роль</span>
                            <strong>{user.role}</strong>
                        </div>

                        <div className="profile-detail">
                            <span>Сессия действительна до</span>
                            <strong>
                                {new Date(user.expiresAt).toLocaleString('ru-RU')}
                            </strong>
                        </div>
                    </div>
                </section>
            </div>
        </div>
    );
}

export default ProfilePage;