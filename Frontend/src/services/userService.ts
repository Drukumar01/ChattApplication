import api from './api';
import { User, ApiResponse } from '../types';



interface UpdateUserRequest {
  firstName: string;
  lastName: string;
  bio?: string;
  avatarUrl?: string;
}


export const userService = {
  getCurrentUser: async (): Promise<User> => {
    const response = await api.get<ApiResponse<User>>('/users/me');
    return response.data.data;
  },


  getUserById: async (id: string): Promise<User> => {
    const response = await api.get<ApiResponse<User>>(`/users/${id}`);
    return response.data.data;
  },


  updateProfile: async (data: UpdateUserRequest): Promise<User> => {
    const response = await api.put<ApiResponse<User>>('/users/me', data);
    return response.data.data;
  },


  searchUsers: async (term: string): Promise<User[]> => {
    const response = await api.get<ApiResponse<User[]>>('/users/search', {
      params: { term },
    });
    return response.data.data;
  },


  getOnlineUsers: async (): Promise<User[]> => {
    const response = await api.get<ApiResponse<User[]>>('/users/online');
    return response.data.data;
  },
};

