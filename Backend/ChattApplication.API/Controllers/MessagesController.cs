using ChattApplication.Application.DTOs;
using ChattApplication.Application.Helpers;
using ChattApplication.Application.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;



namespace ChattApplication.API.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<SendMessageRequest> _sendMessageValidator;


public MessagesController(
    IMessageService messageService,
    ICurrentUserService currentUserService,
    IValidator<SendMessageRequest> sendMessageValidator)
{
    _messageService = messageService;
    _currentUserService = currentUserService;
    _sendMessageValidator = sendMessageValidator;
}

[HttpPost]
public async Task<ActionResult<ApiResponse<MessageDto>>> SendMessage([FromBody] SendMessageRequest request)
{
    var validationResult = await _sendMessageValidator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return BadRequest(ApiResponse<MessageDto>.FailureResponse("Validation failed.", validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

    var message = await _messageService.SendMessageAsync(request, _currentUserService.UserId);
    return Ok(ApiResponse<MessageDto>.SuccessResponse(message, "Message sent successfully."));
}

[HttpGet("chat/{chatId:guid}")]
public async Task<ActionResult<ApiResponse<PaginatedResponse<MessageDto>>>> GetChatMessages(
    Guid chatId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 50)
{
    var messages = await _messageService.GetChatMessagesAsync(chatId, _currentUserService.UserId, pageNumber, pageSize);
    return Ok(ApiResponse<PaginatedResponse<MessageDto>>.SuccessResponse(messages));
}

[HttpPut("{messageId:guid}/read")]
public async Task<ActionResult<ApiResponse<object>>> MarkAsRead(Guid messageId)
{
    await _messageService.MarkAsReadAsync(messageId, _currentUserService.UserId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Message marked as read."));
}

[HttpGet("chat/{chatId:guid}/unread")]
public async Task<ActionResult<ApiResponse<int>>> GetUnreadCount(Guid chatId)
{
    var count = await _messageService.GetUnreadCountAsync(chatId, _currentUserService.UserId);
    return Ok(ApiResponse<int>.SuccessResponse(count));
}

[HttpDelete("{messageId:guid}")]
public async Task<ActionResult<ApiResponse<object>>> DeleteMessage(Guid messageId)
{
    await _messageService.DeleteMessageAsync(messageId, _currentUserService.UserId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Message deleted successfully."));
}

}