using ChattApplication.Application.DTOs;
using ChattApplication.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;



namespace ChattApplication.API.Hubs;


[Authorize]
public class ChatHub : Hub
{
    private readonly IChatService _chatService;
    private readonly IMessageService _messageService;
    private readonly IUserService _userService;


public ChatHub(IChatService chatService, IMessageService messageService, IUserService userService)
{
    _chatService = chatService;
    _messageService = messageService;
    _userService = userService;
}

public override async Task OnConnectedAsync()
{
    var userId = GetUserId();
    if (userId == Guid.Empty) return;

    // Update online status
    await _userService.UpdateOnlineStatusAsync(userId, true);

    // Join all chat groups
    var chats = await _chatService.GetUserChatsAsync(userId);
    foreach (var chat in chats)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"chat_{chat.Id}");
    }

    // Notify others
    await Clients.Others.SendAsync("UserOnline", userId);

    await base.OnConnectedAsync();
}

public override async Task OnDisconnectedAsync(Exception? exception)
{
    var userId = GetUserId();
    if (userId == Guid.Empty) return;

    await _userService.UpdateOnlineStatusAsync(userId, false);
    await Clients.Others.SendAsync("UserOffline", userId);

    await base.OnDisconnectedAsync(exception);
}

public async Task SendMessage(SendMessageRequest request)
{
    var senderId = GetUserId();
    var message = await _messageService.SendMessageAsync(request, senderId);

    // Broadcast to all users in the chat group
    await Clients.Group($"chat_{request.ChatId}").SendAsync("ReceiveMessage", message);
}

public async Task MarkAsRead(Guid messageId, Guid chatId)
{
    var userId = GetUserId();
    await _messageService.MarkAsReadAsync(messageId, userId);

    // Notify sender that message was read
    await Clients.Group($"chat_{chatId}").SendAsync("MessagesRead", new
    {
        MessageId = messageId,
        UserId = userId,
        ChatId = chatId
    });

    // Update unread count
    var unreadCount = await _messageService.GetUnreadCountAsync(chatId, userId);
    await Clients.Caller.SendAsync("UnreadCountUpdated", chatId, unreadCount);
}

public async Task Typing(Guid chatId)
{
    var userId = GetUserId();
    await Clients.Group($"chat_{chatId}").SendAsync("Typing", userId, chatId);
}

public async Task StopTyping(Guid chatId)
{
    var userId = GetUserId();
    await Clients.Group($"chat_{chatId}").SendAsync("StopTyping", userId, chatId);
}

public async Task JoinChat(Guid chatId)
{
    await Groups.AddToGroupAsync(Context.ConnectionId, $"chat_{chatId}");
}

public async Task LeaveChat(Guid chatId)
{
    await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"chat_{chatId}");
}

private Guid GetUserId()
{
    var userIdClaim = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    return userIdClaim is not null ? Guid.Parse(userIdClaim) : Guid.Empty;
}

}