import React, { useState, useEffect, useRef, useCallback } from "react";
import { Chat, Message } from "../../types";
import { useChatStore } from "../../context/chatStore";
import { useAuthStore } from "../../context/authStore";
import { signalrService } from "../../services/signalrService";
import { messageService } from "../../services/messageService";
import { FiSend, FiArrowLeft, FiMoreVertical } from "react-icons/fi";
import { format } from "date-fns";
import clsx from "clsx";
import { chatService } from "../../services/chatService";

interface ChatWindowProps {
  chat: Chat;
  onBack?: () => void;
}

const ChatWindow: React.FC<ChatWindowProps> = ({ chat, onBack }) => {
  const [messageInput, setMessageInput] = useState("");
  const [isTyping, setIsTyping] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);
  const typingTimeoutRef = useRef<ReturnType<typeof setTimeout>>();
  const {
    messages,
    loadMessages,
    addMessage,
    setTypingUser,
    removeTypingUser,
    removeChat,
    archiveChat,
    pinChat,
  } = useChatStore();
  const { user: currentUser } = useAuthStore();

  useEffect(() => {
    loadMessages(chat.id);
    signalrService.joinChat(chat.id);

    // Set up SignalR event listeners
    signalrService.onReceiveMessage((message: Message) => {
      addMessage(message);
    });

    signalrService.onTyping((userId: string, chatId: string) => {
      if (chatId === chat.id && userId !== currentUser?.id) {
        setTypingUser(chatId, userId);
      }
    });

    signalrService.onStopTyping((userId: string, chatId: string) => {
      if (chatId === chat.id) {
        removeTypingUser(chatId, userId);
      }
    });

    return () => {
      signalrService.offReceiveMessage();
      signalrService.offTyping();
      signalrService.offStopTyping();
      signalrService.leaveChat(chat.id);
    };
  }, [
    chat.id,
    loadMessages,
    addMessage,
    setTypingUser,
    removeTypingUser,
    currentUser?.id,
  ]);

  // Auto-scroll to bottom on new messages
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages]);

  // Auto-mark messages as read
  useEffect(() => {
    const unreadMessages = messages.filter(
      (m) => !m.isRead && m.senderId !== currentUser?.id,
    );
    unreadMessages.forEach((m) => {
      signalrService.markAsRead(m.id, chat.id);
    });
  }, [messages, chat.id, currentUser?.id]);

  const handleSendMessage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!messageInput.trim()) return;

    const content = messageInput.trim();
    setMessageInput("");

    try {
      await signalrService.sendMessage(chat.id, content);
    } catch {
      // Fallback to REST API
      try {
        const message = await messageService.sendMessage({
          chatId: chat.id,
          content,
          type: "Text",
        });
        addMessage(message);
      } catch {
        // Handle error
      }
    }

    // Stop typing indicator
    await signalrService.stopTyping(chat.id);
    setIsTyping(false);
  };

  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setMessageInput(e.target.value);

    // Send typing indicator
    if (!isTyping) {
      setIsTyping(true);
      signalrService.sendTyping(chat.id);
    }

    // Reset typing timeout (3 seconds)
    if (typingTimeoutRef.current) {
      clearTimeout(typingTimeoutRef.current);
    }

    typingTimeoutRef.current = setTimeout(() => {
      setIsTyping(false);
      signalrService.stopTyping(chat.id);
    }, 3000);
  };

  const getChatDisplayName = useCallback((): string => {
    if (chat.isGroupChat) return chat.name;
    const otherUser = chat.members.find((m) => m.id !== currentUser?.id);
    return otherUser?.fullName || "Unknown User";
  }, [chat, currentUser?.id]);

  const isOwnMessage = (message: Message): boolean => {
    return message.senderId === currentUser?.id;
  };

  const formatMessageTime = (date: string): string => {
    return format(new Date(date), "HH:mm");
  };

  // Check if someone is typing in this chat
  const typingUser = useChatStore.getState().typingUsers.get(chat.id);

  const [menuOpen, setMenuOpen] = useState(false);
  const [menuPosition, setMenuPosition] = useState({ x: 0, y: 0 });
  const [selectedChat, setSelectedChat] = useState<Chat | null>(null);

  const handleMenuClick = (e: React.MouseEvent, chat: Chat) => {
    e.preventDefault();

    setSelectedChat(chat);
    setMenuPosition({
      x: e.clientX,
      y: e.clientY,
    });

    setMenuOpen(true);
  };

  const handleDeleteChat = async () => {
  if (!selectedChat) return;

  try {
    await chatService.deleteForMe(selectedChat.id); // Backend API

    removeChat(selectedChat.id); // Zustand Store

    setMenuOpen(false);
  } catch (error) {
    console.error("Delete failed:", error);
  }
};

const handleArchiveChat = async () => {
  if (!selectedChat) return;

  try {
    await chatService.archiveChat(selectedChat.id);

    archiveChat(selectedChat.id);

    setMenuOpen(false);
  } catch (error) {
    console.error("Archive failed:", error);
  }
};

const handlePinChat = async () => {
  if (!selectedChat) return;

  try {
    await chatService.pinChat(selectedChat.id);

    pinChat(selectedChat.id);

    setMenuOpen(false);
  } catch (error) {
    console.error("Pin failed:", error);
  }
};

  return (
    <div className="flex-1 flex flex-col bg-dark-950">
      {/* Header */}
      <div className="relative px-4 py-3 bg-dark-900 border-b border-dark-700 flex items-center gap-3">
        {onBack && (
          <button
            onClick={onBack}
            className="text-dark-400 hover:text-dark-200 lg:hidden"
          >
            <FiArrowLeft size={20} />
          </button>
        )}
        <div className="w-10 h-10 rounded-full bg-dark-600 flex items-center justify-center text-sm font-medium text-dark-200">
          {chat.isGroupChat
            ? "👥"
            : getChatDisplayName()
                .split(" ")
                .map((n) => n[0])
                .join("")
                .slice(0, 2)}
        </div>
        <div className="flex-1">
          <h3 className="font-medium text-dark-100 text-sm">
            {getChatDisplayName()}
          </h3>
          <p className="text-xs text-dark-400">
            {chat.isGroupChat
              ? `${chat.members.length} members`
              : chat.members.find((m) => m.id !== currentUser?.id)?.isOnline
                ? "Online"
                : "Offline"}
          </p>
        </div>
        <button
          onClick={(e) => handleMenuClick(e, chat)}
          className="text-dark-400 hover:text-dark-200"
        >
          <FiMoreVertical size={20} />
        </button>
        {menuOpen && selectedChat && (
          <div className="absolute right-4 top-14 w-44 bg-dark-900 border border-dark-700 rounded-lg shadow-xl z-50 overflow-hidden">

            <button
              onClick={handlePinChat}
              className="w-full text-left px-4 py-3 hover:bg-dark-800 transition"
            >
              📌 Pin Chat
            </button>

            <button
              onClick={handleArchiveChat}
              className="w-full text-left px-4 py-3 hover:bg-dark-800 transition"
            >
              📦 Archive Chat
            </button>

            <button
              onClick={handleDeleteChat}
              className="w-full text-left px-4 py-3 text-red-400 hover:bg-red-900/20 transition"
            >
              🗑 Delete Chat
            </button>

          </div>
        )}
      </div>

      {/* Messages */}
      <div className="flex-1 overflow-y-auto p-4 space-y-3">
        {messages.map((message) => (
          <div
            key={message.id}
            className={clsx(
              "flex animate-fade-in",
              isOwnMessage(message) ? "justify-end" : "justify-start",
            )}
          >
            <div
              className={clsx(
                "max-w-[70%] rounded-2xl px-4 py-2",
                isOwnMessage(message)
                  ? "chat-bubble-own rounded-br-md"
                  : "chat-bubble-other rounded-bl-md",
              )}
            >
              {!isOwnMessage(message) && chat.isGroupChat && (
                <p className="text-xs font-medium text-primary-400 mb-0.5">
                  {message.senderName}
                </p>
              )}
              <p className="text-sm text-dark-100 break-words">
                {message.content}
              </p>
              <div className="flex items-center gap-1 mt-1">
                <span
                  className={clsx(
                    "text-[10px]",
                    isOwnMessage(message)
                      ? "text-primary-200"
                      : "text-dark-500",
                  )}
                >
                  {formatMessageTime(message.createdAt)}
                </span>
                {isOwnMessage(message) && (
                  <span className="text-[10px] text-primary-300">
                    {message.isRead ? "✓✓" : "✓"}
                  </span>
                )}
              </div>
            </div>
          </div>
        ))}

        {/* Typing Indicator */}
        {typingUser && (
          <div className="flex justify-start animate-fade-in">
            <div className="chat-bubble-other rounded-2xl rounded-bl-md px-4 py-3">
              <div className="typing-indicator">
                <span></span>
                <span></span>
                <span></span>
              </div>
            </div>
          </div>
        )}

        <div ref={messagesEndRef} />
      </div>

      {/* Message Input */}
      <div className="px-4 py-3 bg-dark-900 border-t border-dark-700">
        <form onSubmit={handleSendMessage} className="flex items-center gap-2">
          <input
            type="text"
            value={messageInput}
            onChange={handleInputChange}
            className="input-field flex-1"
            placeholder="Type a message..."
          />
          <button
            type="submit"
            disabled={!messageInput.trim()}
            className="btn-primary p-2.5 rounded-xl disabled:opacity-50"
          >
            <FiSend size={18} />
          </button>
        </form>
      </div>
    </div>
  );
};

export default ChatWindow;
