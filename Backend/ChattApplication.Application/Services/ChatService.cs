using AutoMapper;
using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Exceptions;
using ChattApplication.Domain.Interfaces;



namespace ChattApplication.Application.Services;


public class ChatService : IChatService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


public ChatService(IUnitOfWork unitOfWork, IMapper mapper)
{
    _unitOfWork = unitOfWork;
    _mapper = mapper;
}

public async Task<ChatDto> CreateChatAsync(CreateChatRequest request, Guid currentUserId)
{
    if (!request.IsGroupChat && request.MemberIds.Count == 1)
    {
        // Private chat - check if one already exists
        var otherUserId = request.MemberIds.First();
        var existingChat = await _unitOfWork.Chats.GetPrivateChatBetweenUsersAsync(
            currentUserId, otherUserId);

        if (existingChat is not null)
            return await MapChatToDtoAsync(existingChat, currentUserId);
    }

    var chat = new Chat
    {
        Name = request.Name ?? string.Empty,
        IsGroupChat = request.IsGroupChat,
        GroupAdminId = request.IsGroupChat ? currentUserId : null,
        Description = request.IsGroupChat ? "Group chat" : null
    };

    // Add current user as admin/member
    var members = new List<ChatMember>
    {
        new()
        {
            ChatId = chat.Id,
            UserId = currentUserId,
            Role = request.IsGroupChat ? "Admin" : "Member"
        }
    };

    // Add other members
    foreach (var memberId in request.MemberIds.Where(id => id != currentUserId))
    {
        var userExists = await _unitOfWork.Users.GetByIdAsync(memberId);
        if (userExists is null)
            throw new NotFoundException(nameof(User), memberId);

        members.Add(new ChatMember
        {
            ChatId = chat.Id,
            UserId = memberId,
            Role = "Member"
        });
    }

    chat.Members = members;

    await _unitOfWork.Chats.AddAsync(chat);
    await _unitOfWork.SaveChangesAsync();

    return await MapChatToDtoAsync(chat, currentUserId);
}

public async Task<ChatDto> GetChatByIdAsync(Guid chatId, Guid currentUserId)
{
    var isInChat = await _unitOfWork.Chats.IsUserInChatAsync(currentUserId, chatId);
    if (!isInChat)
        throw new ForbiddenException("You are not a member of this chat.");

    var chat = await _unitOfWork.Chats.GetChatWithMembersAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    return await MapChatToDtoAsync(chat, currentUserId);
}

public async Task<IEnumerable<ChatDto>> GetUserChatsAsync(Guid userId)
{
    Console.WriteLine("Current User = " + userId);

    var chats = await _unitOfWork.Chats.GetUserChatsAsync(userId);

    Console.WriteLine("Chats Count = " + chats.Count());

    var result = new List<ChatDto>();

    foreach (var chat in chats)
    {
        Console.WriteLine("Chat = " + chat.Id);

        var dto = await MapChatToDtoAsync(chat, userId);

        Console.WriteLine($"Pinned={dto.IsPinned} Archived={dto.IsArchived}");

        result.Add(dto);
    }

    return result;
}
public async Task<ChatDto> UpdateChatAsync(Guid chatId, UpdateChatRequest request, Guid currentUserId)
{
    var chat = await _unitOfWork.Chats.GetChatWithMembersAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    if (chat.GroupAdminId != currentUserId)
        throw new ForbiddenException("Only the group admin can update this chat.");

    if (request.Name is not null) chat.Name = request.Name;
    if (request.Description is not null) chat.Description = request.Description;
    if (request.GroupImage is not null) chat.GroupImage = request.GroupImage;

    _unitOfWork.Chats.Update(chat);
    await _unitOfWork.SaveChangesAsync();

    return await MapChatToDtoAsync(chat, currentUserId);
}

public async Task DeleteChatAsync(Guid chatId, Guid currentUserId)
{
    var chat = await _unitOfWork.Chats.GetByIdAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    if (chat.GroupAdminId != currentUserId)
        throw new ForbiddenException("Only the group admin can delete this chat.");

    chat.IsDeleted = true;
    _unitOfWork.Chats.Update(chat);
    await _unitOfWork.SaveChangesAsync();
}

public async Task DeleteForMeAsync(Guid chatId, Guid currentUserId)
{
    var member = await _unitOfWork.Chats.GetChatMemberAsync(chatId, currentUserId);

    if (member == null)
        throw new ForbiddenException("Not a member of this chat.");

    member.IsDeleted = true;

    await _unitOfWork.SaveChangesAsync();
}

public async Task<ChatDto> AddMemberAsync(Guid chatId, AddMemberRequest request, Guid currentUserId)
{
    var chat = await _unitOfWork.Chats.GetChatWithMembersAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    if (!chat.IsGroupChat)
        throw new ValidationException("Cannot add members to a private chat.");

    if (chat.GroupAdminId != currentUserId)
        throw new ForbiddenException("Only the group admin can add members.");

    var user = await _unitOfWork.Users.GetByIdAsync(request.UserId)
        ?? throw new NotFoundException(nameof(User), request.UserId);

    var isAlreadyMember = chat.Members.Any(m => m.UserId == request.UserId);
    if (isAlreadyMember)
        throw new ConflictException("User is already a member of this chat.");

    chat.Members.Add(new ChatMember
    {
        ChatId = chatId,
        UserId = request.UserId,
        Role = "Member"
    });

    _unitOfWork.Chats.Update(chat);
    await _unitOfWork.SaveChangesAsync();

    return await MapChatToDtoAsync(chat, currentUserId);
}

public async Task RemoveMemberAsync(Guid chatId, RemoveMemberRequest request, Guid currentUserId)
{
    var chat = await _unitOfWork.Chats.GetChatWithMembersAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    if (chat.GroupAdminId != currentUserId)
        throw new ForbiddenException("Only the group admin can remove members.");

    var member = chat.Members.FirstOrDefault(m => m.UserId == request.UserId)
        ?? throw new NotFoundException("Chat member", request.UserId);

    if (member.UserId == chat.GroupAdminId)
        throw new ValidationException("Cannot remove the group admin.");

    chat.Members.Remove(member);
    _unitOfWork.Chats.Update(chat);
    await _unitOfWork.SaveChangesAsync();
}

public async Task LeaveChatAsync(Guid chatId, Guid currentUserId)
{
    var chat = await _unitOfWork.Chats.GetChatWithMembersAsync(chatId)
        ?? throw new NotFoundException(nameof(Chat), chatId);

    var member = chat.Members.FirstOrDefault(m => m.UserId == currentUserId)
        ?? throw new NotFoundException("Chat member", currentUserId);

    if (chat.IsGroupChat && chat.GroupAdminId == currentUserId)
    {
        // Admin leaving - transfer admin or delete group
        var nextAdmin = chat.Members.FirstOrDefault(m => m.UserId != currentUserId);
        if (nextAdmin is not null)
        {
            chat.GroupAdminId = nextAdmin.UserId;
            nextAdmin.Role = "Admin";
        }
        else
        {
            chat.IsDeleted = true;
        }
    }

    chat.Members.Remove(member);
    _unitOfWork.Chats.Update(chat);
    await _unitOfWork.SaveChangesAsync();
}

public async Task ArchiveChatAsync(Guid chatId, Guid currentUserId)
{
    var member = await _unitOfWork.Chats
        .GetChatMemberAsync(chatId,currentUserId);

    if(member == null)
        throw new ForbiddenException("Not member.");

    member.IsArchived=!member.IsArchived;

    member.ArchivedAt=member.IsArchived
        ? DateTime.UtcNow
        : null;

    await _unitOfWork.SaveChangesAsync();
}

public async Task PinChatAsync(Guid chatId, Guid currentUserId)
{
    var member = await _unitOfWork.Chats
        .GetChatMemberAsync(chatId, currentUserId);

    if (member == null)
        throw new ForbiddenException("Not member.");

    Console.WriteLine("Before = " + member.IsPinned);

    member.IsPinned = !member.IsPinned;

    Console.WriteLine("After = " + member.IsPinned);

    member.PinnedAt = member.IsPinned
        ? DateTime.UtcNow
        : null;

    await _unitOfWork.SaveChangesAsync();
}
private async Task<ChatDto> MapChatToDtoAsync(Chat chat, Guid currentUserId)
{
    var fullChat = await _unitOfWork.Chats.GetChatWithMembersAsync(chat.Id);

    if (fullChat == null)
        return _mapper.Map<ChatDto>(chat);

    var dto = _mapper.Map<ChatDto>(fullChat);

    dto.Members = _mapper.Map<List<UserDto>>(
        fullChat.Members.Select(x => x.User).ToList());

    var member = fullChat.Members
        .FirstOrDefault(x => x.UserId == currentUserId);

    if (member != null)
    {
        dto.IsPinned = member.IsPinned;
        dto.IsArchived = member.IsArchived;
        dto.PinnedAt = member.PinnedAt;
        dto.ArchivedAt = member.ArchivedAt;
    }

    var last = await _unitOfWork.Chats.GetChatWithMessagesAsync(chat.Id, 1, 1);

    if (last?.Messages.Any() == true)
    {
        dto.LastMessage = _mapper.Map<MessageDto>(
            last.Messages.OrderByDescending(x => x.CreatedAt).First());
    }

    return dto;
    Console.WriteLine("===== MAPCHAT EXECUTED =====");
Console.WriteLine($"Pinned = {member?.IsPinned}");
Console.WriteLine($"Archived = {member?.IsArchived}");
}
}