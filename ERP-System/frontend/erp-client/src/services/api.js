import axios from 'axios';
import { useAuthStore } from '../store/authStore';
import toast from 'react-hot-toast';

const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' }
});

api.interceptors.request.use((config) => {
  const { token } = useAuthStore.getState();
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (res) => res,
  async (error) => {
    const original = error.config;
    if (error.response?.status === 401 && !original._retry) {
      original._retry = true;
      const { refreshToken, setAuth, logout } = useAuthStore.getState();
      try {
        const { token } = useAuthStore.getState();
        const res = await axios.post('/api/auth/refresh', { token, refreshToken });
        setAuth(res.data.data);
        original.headers.Authorization = `Bearer ${res.data.data.token}`;
        return api(original);
      } catch {
        logout();
        window.location.href = '/login';
      }
    }
    const msg = error.response?.data?.message || 'An error occurred';
    if (error.response?.status !== 401) toast.error(msg);
    return Promise.reject(error);
  }
);

export default api;
