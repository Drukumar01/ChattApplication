import { create } from 'zustand';
import { User, LoginRequest, RegisterRequest } from '../types';
import { authService } from '../services/authService';

interface AuthState {
  user: User | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  isInitialized: boolean;
  error: string | null;

  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => Promise<void>;
  setUser: (user: User) => void;
  clearError: () => void;
  initialize: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  isAuthenticated: false,
  isLoading: false,
  isInitialized: false,
  error: null,

  login: async (data: LoginRequest) => {
    set({ isLoading: true, error: null });

    try {
      const response = await authService.login(data);

      set({
        user: response.user,
        isAuthenticated: true,
        isInitialized: true,
        isLoading: false,
      });
    } catch (error: unknown) {
      const message =
        (error as { response?: { data?: { message?: string } } })?.response?.data?.message ??
        'Login failed';

      set({
        error: message,
        isLoading: false,
      });

      throw error;
    }
  },

  register: async (data: RegisterRequest) => {
    set({ isLoading: true, error: null });

    try {
      const response = await authService.register(data);

      set({
        user: response.user,
        isAuthenticated: true,
        isInitialized: true,
        isLoading: false,
      });
    } catch (error: unknown) {
      const message =
        (error as { response?: { data?: { message?: string } } })?.response?.data?.message ??
        'Registration failed';

      set({
        error: message,
        isLoading: false,
      });

      throw error;
    }
  },

  logout: async () => {
    try {
      await authService.logout();
    } finally {
      set({
        user: null,
        isAuthenticated: false,
        isInitialized: true,
        error: null,
      });
    }
  },

  setUser: (user: User) =>
    set({
      user,
      isAuthenticated: true,
      isInitialized: true,
    }),

  clearError: () =>
    set({
      error: null,
    }),

  initialize: async () => {
    const user = authService.getCurrentUser();
    const isAuthenticated = authService.isAuthenticated();

    set({
      user: user ?? null,
      isAuthenticated: !!(user && isAuthenticated),
      isInitialized: true,
    });
  },
}));