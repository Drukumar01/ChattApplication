import api from './api';
import { Chat, CreateChatRequest, UpdateChatRequest, ApiResponse } from '../types';



export const chatService = {
  getUserChats: async (): Promise<Chat[]> => {
    
    const response = await api.get<ApiResponse<Chat[]>>('/chats');
    
    return response.data.data;
    
  },


  getChatById: async (id: string): Promise<Chat> => {
    const response = await api.get<ApiResponse<Chat>>(`/chats/${id}`);
    return response.data.data;
    
  },


  createChat: async (data: CreateChatRequest): Promise<Chat> => {
    const response = await api.post<ApiResponse<Chat>>('/chats', data);
    return response.data.data;
  },


  updateChat: async (id: string, data: UpdateChatRequest): Promise<Chat> => {
    const response = await api.put<ApiResponse<Chat>>(`/chats/${id}`, data);
    return response.data.data;
  },


  deleteChat: async (id: string): Promise<void> => {
    await api.delete(`/chats/${id}`);
  },


  addMember: async (chatId: string, userId: string): Promise<Chat> => {
    const response = await api.post<ApiResponse<Chat>>(`/chats/${chatId}/members`, { userId });
    return response.data.data;
  },


  removeMember: async (chatId: string, userId: string): Promise<void> => {
    await api.delete(`/chats/${chatId}/members`, { data: { userId } });
  },


  leaveChat: async (chatId: string): Promise<void> => {
    await api.post(`/chats/${chatId}/leave`);
  },

  archiveChat: async (chatId: string): Promise<void> => {
    await api.put(`/chats/${chatId}/archive`);
  },

  pinChat: async (chatId: string): Promise<void> => {
    await api.put(`/chats/${chatId}/pin`);
  },

  deleteForMe: async (chatId: string): Promise<void> => {
  await api.delete(`/chats/${chatId}/deleteforme`);
  },
};