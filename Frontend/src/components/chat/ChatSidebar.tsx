import React, { useState, useEffect } from 'react';
import { Chat, User, CreateChatRequest } from '../../types';
import { useChatStore } from '../../context/chatStore';
import { useAuthStore } from '../../context/authStore';
import { chatService } from '../../services/chatService';
import { userService } from '../../services/userService';
import { FiSearch, FiPlus, FiMessageCircle, FiUsers, FiX, FiCheck, FiArchive, FiBookmark } from 'react-icons/fi';
import { formatDistanceToNow } from 'date-fns';
import clsx from 'clsx';



interface ChatSidebarProps {
  onSelectChat: (chat: Chat) => void;
  activeChatId?: string;
}


const ChatSidebar: React.FC<ChatSidebarProps> = ({ onSelectChat, activeChatId }) => {
  const [searchTerm, setSearchTerm] = useState('');
  const [isCreatingChat, setIsCreatingChat] = useState(false);
  const [isGroupChat, setIsGroupChat] = useState(false);
  const [chatName, setChatName] = useState('');
  const [userSearchTerm, setUserSearchTerm] = useState('');
  const [searchResults, setSearchResults] = useState<User[]>([]);
  const [selectedUsers, setSelectedUsers] = useState<User[]>([]);
  const { chats, loadChats, addChat } = useChatStore();
  const { user: currentUser } = useAuthStore();
  const [activeTab, setActiveTab] = useState<'all' | 'pinned' | 'archived'>('all');
  


  useEffect(() => {
    loadChats(currentUser?.id || '');
  }, [loadChats, currentUser?.id]);


  const handleUserSearch = async (term: string) => {
    setUserSearchTerm(term);
    if (term.length >= 2) {
      try {
        const users = await userService.searchUsers(term);
        setSearchResults(users.filter((u) => u.id !== currentUser?.id));
      } catch {
        setSearchResults([]);
      }
    } else {
      setSearchResults([]);
    }
  };


  const toggleUserSelection = (user: User) => {
    setSelectedUsers((prev) =>
      prev.some((u) => u.id === user.id)
        ? prev.filter((u) => u.id !== user.id)
        : [...prev, user]
    );
  };


  const handleCreateChat = async () => {
    if (selectedUsers.length === 0) return;


try {
  const request: CreateChatRequest = {
    isGroupChat,
    memberIds: selectedUsers.map((u) => u.id),
    name: isGroupChat ? chatName : undefined,
  };

  const chat = await chatService.createChat(request);
  addChat(chat);
  onSelectChat(chat);
  resetCreateChat();
} catch {
  // Handle error
}

  };


  const resetCreateChat = () => {
    setIsCreatingChat(false);
    setIsGroupChat(false);
    setChatName('');
    setUserSearchTerm('');
    setSearchResults([]);
    setSelectedUsers([]);
  };


  const filteredChats = chats
  .filter((chat) => {
    switch (activeTab) {
      case "pinned":
        return chat.isPinned && !chat.isArchived;

      case "archived":
        return chat.isArchived;

      default:
        return !chat.isArchived;
    }
  })
  .filter((chat) => {
    if (!searchTerm) return true;

    const chatName = chat.isGroupChat
      ? chat.name
      : chat.members.find((m) => m.id !== currentUser?.id)?.fullName || chat.name;

    return chatName.toLowerCase().includes(searchTerm.toLowerCase());
  })
  .sort((a, b) => {

    if (activeTab === "all") {

      if (a.isPinned && !b.isPinned)
        return -1;

      if (!a.isPinned && b.isPinned)
        return 1;

    }

    return new Date(b.updatedAt).getTime() -
      new Date(a.updatedAt).getTime();

  });

  const getChatDisplayName = (chat: Chat): string => {
    if (chat.isGroupChat) return chat.name;
    const otherUser = chat.members.find((m) => m.id !== currentUser?.id);
    return otherUser?.fullName || otherUser?.userName || 'Unknown User';
  };


  const getChatAvatar = (chat: Chat): string | undefined => {
    if (chat.isGroupChat) return chat.groupImage;
    const otherUser = chat.members.find((m) => m.id !== currentUser?.id);
    return otherUser?.avatarUrl;
  };


  const getOnlineStatus = (chat: Chat): boolean => {
    if (chat.isGroupChat) return false;
    const otherUser = chat.members.find((m) => m.id !== currentUser?.id);
    return otherUser?.isOnline || false;
  };


  return (
    <div className="w-80 bg-dark-900 border-r border-dark-700 flex flex-col h-full">
      {/* Header */}
      <div className="p-4 border-b border-dark-700">
        <div className="flex items-center justify-between mb-3">
          <h2 className="text-lg font-semibold text-dark-100">{currentUser?.fullName || currentUser?.userName || "User"}</h2>
          <button
            onClick={() => setIsCreatingChat(true)}
            className="p-2 rounded-lg hover:bg-dark-800 text-dark-400 hover:text-primary-400 transition-colors"
          >
            <FiPlus size={20} />
          </button>
        </div>
        <div className="relative">
          <FiSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-dark-400" />
          <input
            type="text"
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
            className="input-field pl-10 text-sm"
            placeholder="Search chats..."
          />
        </div>
        <div className="flex gap-2 mt-3">

  <button
    onClick={() => setActiveTab("all")}
    className={clsx(
      "flex-1 py-2 rounded-lg text-sm transition",
      activeTab === "all"
        ? "bg-primary-600 text-white"
        : "bg-dark-800 text-dark-400 hover:text-white"
    )}
  >
    All
  </button>

  <button
    onClick={() => setActiveTab("pinned")}
    className={clsx(
      "flex-1 py-2 rounded-lg text-sm transition",
      activeTab === "pinned"
        ? "bg-primary-600 text-white"
        : "bg-dark-800 text-dark-400 hover:text-white"
    )}
  >
    <FiBookmark className="inline mr-1" />
    Pinned
  </button>

  <button
    onClick={() => setActiveTab("archived")}
    className={clsx(
      "flex-1 py-2 rounded-lg text-sm transition",
      activeTab === "archived"
        ? "bg-primary-600 text-white"
        : "bg-dark-800 text-dark-400 hover:text-white"
    )}
  >
    <FiArchive className="inline mr-1" />
    Archived
  </button>

</div>
      </div>


  {/* Create Chat Panel */}
  {isCreatingChat && (
    <div className="p-4 border-b border-dark-700 bg-dark-800/50">
      <div className="flex items-center justify-between mb-3">
        <h3 className="text-sm font-medium text-dark-200">New Chat</h3>
        <button onClick={resetCreateChat} className="text-dark-400 hover:text-dark-200">
          <FiX size={18} />
        </button>
      </div>

      <div className="flex gap-2 mb-3">
        <button
          onClick={() => setIsGroupChat(false)}
          className={clsx(
            'flex-1 py-1.5 px-3 rounded-lg text-xs font-medium transition-colors',
            !isGroupChat
              ? 'bg-primary-600 text-white'
              : 'bg-dark-700 text-dark-400 hover:text-dark-200'
          )}
        >
          <FiMessageCircle className="inline mr-1" /> Private
        </button>
        <button
          onClick={() => setIsGroupChat(true)}
          className={clsx(
            'flex-1 py-1.5 px-3 rounded-lg text-xs font-medium transition-colors',
            isGroupChat
              ? 'bg-primary-600 text-white'
              : 'bg-dark-700 text-dark-400 hover:text-dark-200'
          )}
        >
          <FiUsers className="inline mr-1" /> Group
        </button>
      </div>

      {isGroupChat && (
        <input
          value={chatName}
          onChange={(e) => setChatName(e.target.value)}
          className="input-field text-sm mb-2"
          placeholder="Group name..."
        />
      )}

      <div className="relative mb-2">
        <FiSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-dark-400" />
        <input
          value={userSearchTerm}
          onChange={(e) => handleUserSearch(e.target.value)}
          className="input-field pl-10 text-sm"
          placeholder="Search users..."
        />
      </div>

      {/* Selected users */}
      {selectedUsers.length > 0 && (
        <div className="flex flex-wrap gap-1 mb-2">
          {selectedUsers.map((user) => (
            <span
              key={user.id}
              className="inline-flex items-center gap-1 px-2 py-0.5 bg-primary-600/20 text-primary-400 rounded-full text-xs"
            >
              {user.fullName}
              <button onClick={() => toggleUserSelection(user)} className="hover:text-red-400">
                <FiX size={12} />
              </button>
            </span>
          ))}
        </div>
      )}

      {/* Search results */}
      {searchResults.length > 0 && (
        <div className="max-h-32 overflow-y-auto space-y-1">
          {searchResults.map((user) => (
            <button
              key={user.id}
              onClick={() => toggleUserSelection(user)}
              className={clsx(
                'w-full flex items-center gap-2 p-2 rounded-lg text-sm transition-colors',
                selectedUsers.some((u) => u.id === user.id)
                  ? 'bg-primary-600/20 text-primary-400'
                  : 'hover:bg-dark-700 text-dark-300'
              )}
            >
              <div className="w-7 h-7 rounded-full bg-dark-600 flex items-center justify-center text-xs">
                {user.firstName[0]}{user.lastName[0]}
              </div>
              <span>{user.fullName}</span>
              {selectedUsers.some((u) => u.id === user.id) && <FiCheck className="ml-auto" size={14} />}
            </button>
          ))}
        </div>
      )}

      <button
        onClick={handleCreateChat}
        disabled={selectedUsers.length === 0 || (isGroupChat && !chatName)}
        className="btn-primary w-full mt-2 text-sm disabled:opacity-50"
      >
        Create {isGroupChat ? 'Group' : 'Chat'}
      </button>
    </div>
  )}

  {/* Chat List */}
  <div className="flex-1 overflow-y-auto">
    {filteredChats.map((chat) => (
      <button
        key={chat.id}
        onClick={() => onSelectChat(chat)}
        className={clsx(
          'w-full flex items-center gap-3 p-3 hover:bg-dark-800 transition-colors text-left',
          activeChatId === chat.id && 'bg-dark-800'
        )}
      >
        <div className="relative">
          <div className="w-12 h-12 rounded-full bg-dark-600 flex items-center justify-center text-sm font-medium text-dark-200 overflow-hidden">
            {getChatAvatar(chat) ? (
              <img src={getChatAvatar(chat)} alt="" className="w-full h-full object-cover" />
            ) : (
              chat.isGroupChat ? (
                <FiUsers size={20} />
              ) : (
                getChatDisplayName(chat).split(' ').map(n => n[0]).join('').slice(0, 2)
              )
            )}
          </div>
          {getOnlineStatus(chat) && (
            <div className="absolute bottom-0 right-0 w-3.5 h-3.5 bg-green-500 rounded-full border-2 border-dark-900" />
          )}
        </div>

        <div className="flex-1 min-w-0">
          <div className="flex items-center justify-between">
            <div className="flex items-center gap-2 overflow-hidden">

              <span className="font-medium text-dark-100 truncate text-sm">
                {getChatDisplayName(chat)}
              </span>

              {chat.isPinned && (
                <FiBookmark
                  size={13}
                  className="text-primary-400 flex-shrink-0"
                />
              )}
          </div>
             {chat.lastMessage && (
                <span className="text-xs text-dark-500">
                  {formatDistanceToNow(
                    new Date(chat.lastMessage.createdAt),
                    { addSuffix: true }
                  )}
                </span>
              )}

          </div>
          {chat.lastMessage && (
            <p className="text-xs text-dark-400 truncate mt-0.5">
              {chat.lastMessage.senderName}: {chat.lastMessage.content}
            </p>
          )}
        </div>
      </button>
    ))}

    {filteredChats.length === 0 && (
      <div className="p-4 text-center text-dark-500 text-sm">
        {searchTerm ? 'No chats found' : 'No chats yet. Start a new conversation!'}
      </div>
    )}
  </div>
    </div>

  );
};


export default ChatSidebar;