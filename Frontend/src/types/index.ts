// User types
export interface User {
  id: string;
  userName: string;
  email: string;
  firstName: string;
  lastName: string;
  fullName: string;
  avatarUrl?: string;
  bio?: string;
  isOnline: boolean;
  lastSeen?: string;

  user: User;

  isAdmin: boolean;

  // Phase 2 features
  isArchived: boolean;
  isPinned: boolean;
  mutedUntil?: string;
  isBlocked: boolean;
}


// Auth types
export interface AuthResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  user: User;
}


export interface LoginRequest {
  email: string;
  password: string;
}


export interface RegisterRequest {
  userName: string;
  email: string;
  password: string;
  confirmPassword: string;
  firstName: string;
  lastName: string;
}


export interface RefreshTokenRequest {
  accessToken: string;
  refreshToken: string;
}


// Chat types
export interface Chat {
  id: string;
  name: string;
  isGroupChat: boolean;
  groupAdminId?: string;
  groupImage?: string;
  description?: string;
  members: User[];

  isPinned: boolean;
  isArchived: boolean;
  isFavorite: boolean;
  isMuted: boolean;

  pinnedAt?: string;
  archivedAt?: string;
  lastMessage?: Message;
  createdAt: string;
  updatedAt: string;
}


export interface CreateChatRequest {
  name?: string;
  isGroupChat: boolean;
  memberIds: string[];
}


export interface UpdateChatRequest {
  name?: string;
  description?: string;
  groupImage?: string;
}


// Message types
export interface Message {
  id: string;
  chatId: string;
  senderId: string;
  senderName: string;
  senderAvatarUrl?: string;
  content: string;
  type: string;
  mediaUrl?: string;
  replyToId?: string;
  replyToContent?: string;
  replyToSenderName?: string;
  isRead: boolean;
  readAt?: string;
  statuses: MessageStatus[];
  createdAt: string;
}


export interface MessageStatus {
  userId: string;
  userName: string;
  status: 'Sent' | 'Delivered' | 'Read';
  deliveredAt?: string;
  readAt?: string;
}


export interface SendMessageRequest {
  chatId: string;
  content: string;
  type: string;
  mediaUrl?: string;
  replyToId?: string;
}


export interface MarkAsReadRequest {
  chatId: string;
  messageId: string;
}


// API response types
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
  timestamp: string;
}


export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}