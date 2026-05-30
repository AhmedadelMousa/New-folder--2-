import { Bell, Sun, Moon, Menu, Search, LogOut, Languages } from 'lucide-react';
import { useAuthStore } from '../../store/authStore';
import { useNavigate } from 'react-router-dom';
import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import { setLanguage } from '../../i18n';
import api from '../../services/api';

export default function Header({ onToggleSidebar }) {
  const { user, darkMode, toggleDarkMode, logout, notifications, markAllRead } = useAuthStore();
  const [showNotifs, setShowNotifs] = useState(false);
  const [showUser, setShowUser] = useState(false);
  const navigate = useNavigate();
  const { t, i18n } = useTranslation();
  const unread = notifications.filter(n => !n.isRead).length;
  const toggleLang = () => setLanguage(i18n.language === 'ar' ? 'en' : 'ar');

  const handleLogout = async () => {
    try { await api.post('/auth/logout'); } catch {}
    logout();
    navigate('/login');
  };

  return (
    <header className="h-16 flex items-center justify-between px-4 bg-white dark:bg-gray-800 border-b border-gray-200 dark:border-gray-700 sticky top-0 z-40">
      <div className="flex items-center gap-3">
        <button onClick={onToggleSidebar} className="p-2 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700 text-gray-600 dark:text-gray-300">
          <Menu size={20} />
        </button>
        <div className="relative hidden md:block">
          <Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
          <input
            placeholder={t('common.search')}
            className="pl-9 pr-4 py-2 text-sm bg-gray-100 dark:bg-gray-700 rounded-lg border-0 focus:outline-none focus:ring-2 focus:ring-primary-500 w-64 dark:text-white dark:placeholder-gray-400"
          />
        </div>
      </div>

      <div className="flex items-center gap-2">
        {/* Language toggle */}
        <button onClick={toggleLang} title={t('common.language')}
          className="flex items-center gap-1.5 px-2.5 py-2 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700 text-gray-600 dark:text-gray-300 text-sm font-medium">
          <Languages size={18} />
          <span className="hidden sm:inline">{t('common.language')}</span>
        </button>

        {/* Dark mode */}
        <button onClick={toggleDarkMode} className="p-2 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700 text-gray-600 dark:text-gray-300">
          {darkMode ? <Sun size={18} /> : <Moon size={18} />}
        </button>

        {/* Notifications */}
        <div className="relative">
          <button onClick={() => { setShowNotifs(!showNotifs); setShowUser(false); }}
            className="p-2 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700 text-gray-600 dark:text-gray-300 relative">
            <Bell size={18} />
            {unread > 0 && (
              <span className="absolute top-1 right-1 w-4 h-4 bg-red-500 text-white text-[10px] rounded-full flex items-center justify-center font-bold">
                {unread > 9 ? '9+' : unread}
              </span>
            )}
          </button>
          {showNotifs && (
            <div className="absolute right-0 top-full mt-1 w-80 card shadow-xl z-50">
              <div className="flex items-center justify-between p-3 border-b border-gray-100 dark:border-gray-700">
                <span className="font-semibold text-sm dark:text-white">{t('common.notifications')}</span>
                <button onClick={markAllRead} className="text-xs text-primary-600 hover:underline">{t('common.markAllRead')}</button>
              </div>
              <div className="max-h-64 overflow-y-auto">
                {notifications.length === 0 ? (
                  <p className="text-center text-gray-400 py-6 text-sm">{t('common.noNotifications')}</p>
                ) : notifications.slice(0, 10).map((n, i) => (
                  <div key={i} className={`p-3 border-b border-gray-50 dark:border-gray-700 hover:bg-gray-50 dark:hover:bg-gray-700 ${!n.isRead ? 'bg-blue-50 dark:bg-blue-900/10' : ''}`}>
                    <p className="text-sm font-medium dark:text-white">{n.title}</p>
                    <p className="text-xs text-gray-500 dark:text-gray-400 mt-0.5">{n.message}</p>
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>

        {/* User menu */}
        <div className="relative">
          <button onClick={() => { setShowUser(!showUser); setShowNotifs(false); }}
            className="flex items-center gap-2 px-3 py-1.5 rounded-lg hover:bg-gray-100 dark:hover:bg-gray-700">
            <div className="w-7 h-7 bg-primary-600 rounded-full flex items-center justify-center text-white text-xs font-bold">
              {user?.fullName?.charAt(0) ?? 'U'}
            </div>
            <div className="hidden md:block text-left">
              <div className="text-sm font-medium dark:text-white leading-tight">{user?.fullName}</div>
              <div className="text-xs text-gray-500 dark:text-gray-400">{user?.role}</div>
            </div>
          </button>
          {showUser && (
            <div className="absolute right-0 top-full mt-1 w-48 card shadow-xl z-50 py-1">
              <button onClick={handleLogout}
                className="w-full flex items-center gap-2 px-4 py-2 text-sm text-red-600 hover:bg-red-50 dark:hover:bg-red-900/20">
                <LogOut size={15} /> {t('common.logout')}
              </button>
            </div>
          )}
        </div>
      </div>
    </header>
  );
}
