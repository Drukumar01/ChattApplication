import api, { setTokens, clearTokens, getAccessToken } from './api';
import { AuthResponse, LoginRequest, RegisterRequest } from '../types';

const USER_KEY = 'user';

const saveUser = (user: AuthResponse['user']): void => {
  localStorage.setItem(USER_KEY, JSON.stringify(user));
};

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
  timestamp: string;
}

export const authService = {
  login: async (data: LoginRequest): Promise<AuthResponse> => {
    const response = await api.post<ApiResponse<AuthResponse>>('/auth/login', data);
    const authData = response.data.data;

    setTokens(authData.accessToken, authData.refreshToken);
    saveUser(authData.user);

    return authData;
  },

  register: async (data: RegisterRequest): Promise<AuthResponse> => {
    const response = await api.post<ApiResponse<AuthResponse>>('/auth/register', data);
    const authData = response.data.data;

    setTokens(authData.accessToken, authData.refreshToken);
    saveUser(authData.user);

    return authData;
  },

  logout: async (): Promise<void> => {
    try {
      await api.post('/auth/logout');
    } finally {
      clearTokens();
      localStorage.removeItem(USER_KEY);
    }
  },

  getCurrentUser: (): AuthResponse['user'] | null => {
    const userStr = localStorage.getItem(USER_KEY);
    return userStr ? JSON.parse(userStr) : null;
  },

  isAuthenticated: (): boolean => {
    return !!getAccessToken();
  },
};