using AutoMapper;
using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using ChattApplication.Domain.Entities;
using ChattApplication.Domain.Exceptions;
using ChattApplication.Domain.Interfaces;



namespace ChattApplication.Application.Services;


public class MessageService : IMessageService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;


public MessageService(IUnitOfWork unitOfWork, IMapper mapper)
{
    _unitOfWork = unitOfWork;
    _mapper = mapper;
}

public async Task<MessageDto> SendMessageAsync(SendMessageRequest request, Guid senderId)
{
    var isInChat = await _unitOfWork.Chats.IsUserInChatAsync(senderId, request.ChatId);
    if (!isInChat)
        throw new ForbiddenException("You are not a member of this chat.");

    var message = new Message
    {
        ChatId = request.ChatId,
        SenderId = senderId,
        Content = request.Content,
        Type = Enum.Parse<MessageType>(request.Type),
        MediaUrl = request.MediaUrl,
        ReplyToId = request.ReplyToId
    };

    // Auto-add sent status for sender
    message.Statuses.Add(new MessageStatus
    {
        MessageId = message.Id,
        UserId = senderId,
        Status = MessageStatusType.Sent
    });

    await _unitOfWork.Messages.AddAsync(message);
    await _unitOfWork.SaveChangesAsync();

    // Reload with navigation properties
    var savedMessage = await _unitOfWork.Messages.GetMessageWithStatusesAsync(message.Id)
        ?? throw new NotFoundException(nameof(Message), message.Id);

    return MapMessageToDto(savedMessage);
}

public async Task<PaginatedResponse<MessageDto>> GetChatMessagesAsync(
    Guid chatId, Guid userId, int pageNumber = 1, int pageSize = 50)
{
    var isInChat = await _unitOfWork.Chats.IsUserInChatAsync(userId, chatId);
    if (!isInChat)
        throw new ForbiddenException("You are not a member of this chat.");

    var messages = await _unitOfWork.Messages.GetChatMessagesAsync(chatId, pageNumber, pageSize);
    var totalCount = (await _unitOfWork.Messages.FindAsync(m => m.ChatId == chatId)).Count();

    var messageDtos = messages.Select(MapMessageToDto).ToList();

    return new PaginatedResponse<MessageDto>
    {
        Items = messageDtos,
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalCount = totalCount
    };
}

public async Task MarkAsReadAsync(Guid messageId, Guid userId)
{
    await _unitOfWork.Messages.MarkAsReadAsync(messageId, userId);
    await _unitOfWork.SaveChangesAsync();
}

public async Task<int> GetUnreadCountAsync(Guid chatId, Guid userId)
{
    return await _unitOfWork.Messages.GetUnreadCountAsync(chatId, userId);
}

public async Task DeleteMessageAsync(Guid messageId, Guid userId)
{
    var message = await _unitOfWork.Messages.GetByIdAsync(messageId)
        ?? throw new NotFoundException(nameof(Message), messageId);

    if (message.SenderId != userId)
        throw new ForbiddenException("You can only delete your own messages.");

    message.IsDeleted = true;
    _unitOfWork.Messages.Update(message);
    await _unitOfWork.SaveChangesAsync();
}

private MessageDto MapMessageToDto(Message message)
{
    var dto = _mapper.Map<MessageDto>(message);

    if (message.Sender is not null)
    {
        dto.SenderName = message.Sender.FullName;
        dto.SenderAvatarUrl = message.Sender.AvatarUrl;
    }

    if (message.ReplyTo is not null)
    {
        dto.ReplyToContent = message.ReplyTo.Content;
        dto.ReplyToSenderName = message.ReplyTo.Sender?.FullName;
    }

    dto.Statuses = message.Statuses.Select(s => new MessageStatusDto
    {
        UserId = s.UserId,
        UserName = s.User?.FullName ?? string.Empty,
        Status = s.Status.ToString(),
        DeliveredAt = s.DeliveredAt,
        ReadAt = s.ReadAt
    }).ToList();

    return dto;
}

}