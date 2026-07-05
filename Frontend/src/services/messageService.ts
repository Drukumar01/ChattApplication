import api from './api';
import { Message, SendMessageRequest, PaginatedResponse, ApiResponse } from '../types';



export const messageService = {
  getChatMessages: async (
    chatId: string,
    pageNumber: number = 1,
    pageSize: number = 50
  ): Promise<PaginatedResponse<Message>> => {
    const response = await api.get<ApiResponse<PaginatedResponse<Message>>>(
      `/messages/chat/${chatId}`,
      { params: { pageNumber, pageSize } }
    );
    return response.data.data;
  },


  sendMessage: async (data: SendMessageRequest): Promise<Message> => {
    const response = await api.post<ApiResponse<Message>>('/messages', data);
    return response.data.data;
  },


  markAsRead: async (messageId: string): Promise<void> => {
    await api.put(`/messages/${messageId}/read`);
  },


  getUnreadCount: async (chatId: string): Promise<number> => {
    const response = await api.get<ApiResponse<number>>(`/messages/chat/${chatId}/unread`);
    return response.data.data;
  },


  deleteMessage: async (messageId: string): Promise<void> => {
    await api.delete(`/messages/${messageId}`);
  },
};