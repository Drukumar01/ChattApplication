import { create } from 'zustand';
import { Chat, Message } from '../types';
import { chatService } from '../services/chatService';
import { messageService } from '../services/messageService';


interface ChatState {
  chats: Chat[];
  activeChat: Chat | null;
  messages: Message[];
  typingUsers: Map<string, string>; // chatId -> userId
  unreadCounts: Map<string, number>; // chatId -> count
  isLoading: boolean;

  loadChats: (userId: string) => Promise<void>;
  setActiveChat: (chat: Chat | null) => void;
  loadMessages: (chatId: string, page?: number) => Promise<void>;
  addMessage: (message: Message) => void;
  setTypingUser: (chatId: string, userId: string) => void;
  removeTypingUser: (chatId: string, userId: string) => void;
  updateUnreadCount: (chatId: string, count: number) => void;
  markMessagesRead: (chatId: string, messageId: string) => void;
  addChat: (chat: Chat) => void;
  removeChat: (chatId: string) => void;

  archiveChat: (chatId: string) => void;
  pinChat: (chatId: string) => void;
}


export const useChatStore = create<ChatState>((set, get) => ({
  chats: [],
  activeChat: null,
  messages: [],
  typingUsers: new Map(),
  unreadCounts: new Map(),
  isLoading: false,


  loadChats: async () => {
    set({ isLoading: true });
    try {
      const chats = await chatService.getUserChats();
      set({ chats, isLoading: false });
    } catch {
      set({ isLoading: false });
    }
  },


  setActiveChat: (chat: Chat | null) => {
    set({ activeChat: chat, messages: [] });
  },


  loadMessages: async (chatId: string, page: number = 1) => {
    try {
      const response = await messageService.getChatMessages(chatId, page);
      set((state) => ({
        messages: page === 1 ? response.items : [...state.messages, ...response.items],
      }));
    } catch {
      // Handle error silently
    }
  },


  addMessage: (message: Message) => {
    set((state) => ({
      messages: [...state.messages, message],
      chats: state.chats.map((chat) =>
        chat.id === message.chatId
          ? { ...chat, lastMessage: message, updatedAt: message.createdAt }
          : chat
      ),
    }));
  },


  setTypingUser: (chatId: string, userId: string) => {
    set((state) => {
      const newMap = new Map(state.typingUsers);
      newMap.set(chatId, userId);
      return { typingUsers: newMap };
    });
  },


  removeTypingUser: (chatId: string, userId: string) => {
    set((state) => {
      const newMap = new Map(state.typingUsers);
      if (newMap.get(chatId) === userId) {
        newMap.delete(chatId);
      }
      return { typingUsers: newMap };
    });
  },


  updateUnreadCount: (chatId: string, count: number) => {
    set((state) => {
      const newMap = new Map(state.unreadCounts);
      newMap.set(chatId, count);
      return { unreadCounts: newMap };
    });
  },


  markMessagesRead: (chatId: string, messageId: string) => {
    set((state) => ({
      messages: state.messages.map((m) =>
        m.chatId === chatId && m.id === messageId
          ? { ...m, isRead: true }
          : m
      ),
    }));
  },


  addChat: (chat: Chat) => {
    set((state) => ({
      chats: [chat, ...state.chats],
    }));
  },


  removeChat: (chatId: string) => {
    set((state) => ({
      chats: state.chats.filter((c) => c.id !== chatId),
      activeChat: state.activeChat?.id === chatId ? null : state.activeChat,
    }));
  },



  archiveChat: async (chatId) => {

    await chatService.archiveChat(chatId);

    set(state => ({
        chats: state.chats.map(c =>
            c.id === chatId
                ? { ...c, isArchived: !c.isArchived }
                : c
        )
    }));
},

pinChat: async (chatId) => {

    await chatService.pinChat(chatId);

    set(state => {

        const chats = state.chats.map(c =>
            c.id === chatId
                ? { ...c, isPinned: !c.isPinned }
                : c
        );

        chats.sort((a,b)=>Number(b.isPinned)-Number(a.isPinned));

        return {
            chats,
            activeChat:
                state.activeChat?.id===chatId
                ? {
                    ...state.activeChat,
                    isPinned: !state.activeChat.isPinned
                  }
                : state.activeChat
        };
    });
},

    deleteForMe: async (chatId: string) => {
    await chatService.deleteForMe(chatId);

    set((state) => ({
      chats: state.chats.filter((c) => c.id !== chatId),
      activeChat:
        state.activeChat?.id === chatId ? null : state.activeChat,
    }));
  },
}));