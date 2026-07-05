import React from 'react';
import { Chat, User } from '../../types';
import { useAuthStore } from '../../context/authStore';
import { FiSettings, FiLogOut, FiBell, FiMoon, FiEdit, FiShield } from 'react-icons/fi';



interface UserProfileProps {
  chat?: Chat | null;
  currentUser?: User | null;
  onToggleProfile?: () => void;
}


const UserProfile: React.FC<UserProfileProps> = ({ chat, currentUser }) => {
  const { logout, user: authUser } = useAuthStore();
  const displayUser = currentUser || authUser;


  if (chat) {
    // Show chat members panel
    return (
      <div className="w-72 bg-dark-900 border-l border-dark-700 flex flex-col h-full">
        <div className="p-4 border-b border-dark-700">
          <h3 className="font-semibold text-dark-100">
            {chat.isGroupChat ? 'Group Info' : 'Contact Info'}
          </h3>
        </div>


    <div className="p-4 text-center border-b border-dark-700">
      <div className="w-20 h-20 rounded-full bg-dark-600 flex items-center justify-center text-2xl font-medium text-dark-200 mx-auto mb-3">
        {chat.isGroupChat ? '👥' : (
          chat.members.find((m) => m.id !== authUser?.id)?.fullName
            .split(' ').map(n => n[0]).join('').slice(0, 2)
        )}
      </div>
      <h4 className="font-medium text-dark-100">
        {chat.isGroupChat ? chat.name : chat.members.find((m) => m.id !== authUser?.id)?.fullName}
      </h4>
      {chat.isGroupChat && chat.description && (
        <p className="text-sm text-dark-400 mt-1">{chat.description}</p>
      )}
    </div>

    {/* Members list */}
    <div className="flex-1 overflow-y-auto">
      <div className="p-4">
        <h4 className="text-sm font-medium text-dark-300 mb-2">
          Members ({chat.members.length})
        </h4>
        <div className="space-y-2">
          {chat.members.map((member) => (
            <div key={member.id} className="flex items-center gap-3 p-2 rounded-lg hover:bg-dark-800">
              <div className="relative">
                <div className="w-9 h-9 rounded-full bg-dark-600 flex items-center justify-center text-xs font-medium text-dark-200">
                  {member.firstName[0]}{member.lastName[0]}
                </div>
                {member.isOnline && (
                  <div className="absolute bottom-0 right-0 w-2.5 h-2.5 bg-green-500 rounded-full border-2 border-dark-900" />
                )}
              </div>
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium text-dark-200 truncate">{member.fullName}</p>
                {member.id === chat.groupAdminId && (
                  <span className="text-xs text-primary-400 flex items-center gap-1">
                    <FiShield size={10} /> Admin
                  </span>
                )}
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  </div>
);

  }


  // Show current user profile
  return (
    <div className="w-72 bg-dark-900 border-l border-dark-700 flex flex-col h-full">
      <div className="p-4 border-b border-dark-700 text-center">
        <div className="w-20 h-20 rounded-full bg-primary-600/20 flex items-center justify-center text-2xl font-medium text-primary-400 mx-auto mb-3">
          {displayUser?.firstName?.[0]}{displayUser?.lastName?.[0]}
        </div>
        <h3 className="font-semibold text-dark-100">{displayUser?.fullName}</h3>
        <p className="text-sm text-dark-400">@{displayUser?.userName}</p>
        {displayUser?.bio && <p className="text-sm text-dark-400 mt-2">{displayUser.bio}</p>}
      </div>


  <div className="flex-1 overflow-y-auto p-4">
    <div className="space-y-1">
      <button className="w-full flex items-center gap-3 p-3 rounded-lg hover:bg-dark-800 text-dark-300 hover:text-dark-100 transition-colors">
        <FiEdit size={18} />
        <span className="text-sm">Edit Profile</span>
      </button>
      <button className="w-full flex items-center gap-3 p-3 rounded-lg hover:bg-dark-800 text-dark-300 hover:text-dark-100 transition-colors">
        <FiBell size={18} />
        <span className="text-sm">Notifications</span>
      </button>
      <button className="w-full flex items-center gap-3 p-3 rounded-lg hover:bg-dark-800 text-dark-300 hover:text-dark-100 transition-colors">
        <FiMoon size={18} />
        <span className="text-sm">Theme</span>
      </button>
      <button className="w-full flex items-center gap-3 p-3 rounded-lg hover:bg-dark-800 text-dark-300 hover:text-dark-100 transition-colors">
        <FiSettings size={18} />
        <span className="text-sm">Settings</span>
      </button>
    </div>
  </div>

  <div className="p-4 border-t border-dark-700">
    <button
      onClick={() => logout()}
      className="w-full flex items-center justify-center gap-2 p-3 rounded-lg bg-red-500/10 text-red-400 hover:bg-red-500/20 transition-colors"
    >
      <FiLogOut size={18} />
      <span className="text-sm font-medium">Logout</span>
    </button>
  </div>
</div>

  );
};


export default UserProfile;