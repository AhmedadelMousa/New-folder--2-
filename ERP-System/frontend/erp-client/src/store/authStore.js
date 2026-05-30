import { create } from 'zustand';
import { persist } from 'zustand/middleware';

export const useAuthStore = create(
  persist(
    (set, get) => ({
      token: null,
      refreshToken: null,
      user: null,
      darkMode: false,
      notifications: [],

      setAuth: (data) => set({
        token: data.token,
        refreshToken: data.refreshToken,
        user: {
          id: data.userId,
          username: data.username,
          email: data.email,
          fullName: data.fullName,
          role: data.role
        }
      }),

      logout: () => set({ token: null, refreshToken: null, user: null }),

      toggleDarkMode: () => set((state) => ({ darkMode: !state.darkMode })),

      addNotification: (notification) => set((state) => ({
        notifications: [notification, ...state.notifications].slice(0, 50)
      })),

      markNotificationRead: (id) => set((state) => ({
        notifications: state.notifications.map(n => n.id === id ? { ...n, isRead: true } : n)
      })),

      markAllRead: () => set((state) => ({
        notifications: state.notifications.map(n => ({ ...n, isRead: true }))
      })),

      unreadCount: () => get().notifications.filter(n => !n.isRead).length
    }),
    {
      name: 'erp-auth',
      partialize: (state) => ({ token: state.token, refreshToken: state.refreshToken, user: state.user, darkMode: state.darkMode })
    }
  )
);
