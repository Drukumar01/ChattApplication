import React, { useState } from 'react';
import { Chat } from '../../types';
import ChatSidebar from '../chat/ChatSidebar';
import ChatWindow from '../chat/ChatWindow';
import UserProfile from '../chat/UserProfile';
import { useChatStore } from '../../context/chatStore';



const ChatLayout: React.FC = () => {
  const [showProfile, setShowProfile] = useState(false);
  const { activeChat, setActiveChat } = useChatStore();


  const handleSelectChat = (chat: Chat) => {
    setActiveChat(chat);
  };


  return (
    <div className="h-screen flex bg-dark-950">
      {/* Sidebar */}
      <ChatSidebar
        onSelectChat={handleSelectChat}
        activeChatId={activeChat?.id}
      />


  {/* Main Chat Area */}
  <div className="flex-1 flex">
    {activeChat ? (
      <>
        <ChatWindow chat={activeChat} />
        {showProfile && (
          <UserProfile
            chat={activeChat}
            onToggleProfile={() => setShowProfile(!showProfile)}
          />
        )}
      </>
    ) : (
      <div className="flex-1 flex items-center justify-center bg-dark-950">
        <div className="text-center">
          <div className="w-24 h-24 rounded-full bg-dark-800 flex items-center justify-center mx-auto mb-4">
            <svg className="w-12 h-12 text-dark-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1.5} d="M8 12h.01M12 12h.01M16 12h.01M21 12c0 4.418-4.038 8-9 8a9.863 9.863 0 01-4.255-.949L3 20l1.395-3.72C3.512 15.042 3 13.574 3 12c0-4.418 4.038-8 9-8s9 3.582 9 8z" />
            </svg>
          </div>
          <h2 className="text-xl font-semibold text-dark-300 mb-2">Welcome to ChatApp</h2>
          <p className="text-dark-500">Select a chat to start messaging</p>
        </div>
      </div>
    )}
  </div>

  {/* Right Profile Panel (show current user when no chat selected) */}
  {showProfile && !activeChat && (
    <UserProfile />
  )}
</div>

  );
};


export default ChatLayout;