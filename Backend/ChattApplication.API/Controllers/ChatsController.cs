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
public class ChatsController : ControllerBase
{
    private readonly IChatService _chatService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IValidator<CreateChatRequest> _createChatValidator;


public ChatsController(
    IChatService chatService,
    ICurrentUserService currentUserService,
    IValidator<CreateChatRequest> createChatValidator)
{
    _chatService = chatService;
    _currentUserService = currentUserService;
    _createChatValidator = createChatValidator;
}

[HttpPost]
public async Task<ActionResult<ApiResponse<ChatDto>>> CreateChat([FromBody] CreateChatRequest request)
{
    var validationResult = await _createChatValidator.ValidateAsync(request);
    if (!validationResult.IsValid)
        return BadRequest(ApiResponse<ChatDto>.FailureResponse("Validation failed.", validationResult.Errors.Select(e => e.ErrorMessage).ToList()));

    var chat = await _chatService.CreateChatAsync(request, _currentUserService.UserId);
    return Ok(ApiResponse<ChatDto>.SuccessResponse(chat, "Chat created successfully."));
}

[HttpGet]
public async Task<ActionResult<ApiResponse<IEnumerable<ChatDto>>>> GetUserChats()
{
    var chats = await _chatService.GetUserChatsAsync(_currentUserService.UserId);
    return Ok(ApiResponse<IEnumerable<ChatDto>>.SuccessResponse(chats));
}

[HttpGet("{id:guid}")]
public async Task<ActionResult<ApiResponse<ChatDto>>> GetChatById(Guid id)
{
    var chat = await _chatService.GetChatByIdAsync(id, _currentUserService.UserId);
    return Ok(ApiResponse<ChatDto>.SuccessResponse(chat));
}

[HttpPut("{id:guid}")]
public async Task<ActionResult<ApiResponse<ChatDto>>> UpdateChat(Guid id, [FromBody] UpdateChatRequest request)
{
    var chat = await _chatService.UpdateChatAsync(id, request, _currentUserService.UserId);
    return Ok(ApiResponse<ChatDto>.SuccessResponse(chat, "Chat updated successfully."));
}

[HttpDelete("{id:guid}")]
public async Task<ActionResult<ApiResponse<object>>> DeleteChat(Guid id)
{
    await _chatService.DeleteChatAsync(id, _currentUserService.UserId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Chat deleted successfully."));
}

[HttpPost("{id:guid}/members")]
public async Task<ActionResult<ApiResponse<ChatDto>>> AddMember(Guid id, [FromBody] AddMemberRequest request)
{
    var chat = await _chatService.AddMemberAsync(id, request, _currentUserService.UserId);
    return Ok(ApiResponse<ChatDto>.SuccessResponse(chat, "Member added successfully."));
}

[HttpDelete("{id:guid}/members")]
public async Task<ActionResult<ApiResponse<object>>> RemoveMember(Guid id, [FromBody] RemoveMemberRequest request)
{
    await _chatService.RemoveMemberAsync(id, request, _currentUserService.UserId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Member removed successfully."));
}

[HttpPost("{id:guid}/leave")]
public async Task<ActionResult<ApiResponse<object>>> LeaveChat(Guid id)
{
    await _chatService.LeaveChatAsync(id, _currentUserService.UserId);
    return Ok(ApiResponse<object>.SuccessResponse(null!, "Left chat successfully."));
}

[HttpPut("{id}/archive")]
public async Task<IActionResult> Archive(Guid id)
{
    await _chatService.ArchiveChatAsync(id,_currentUserService.UserId);

    return Ok();
}

[HttpPut("{id}/pin")]
public async Task<IActionResult> Pin(Guid id)
{
    await _chatService.PinChatAsync(id,_currentUserService.UserId);

    return Ok();
}

[HttpDelete("{id}/deleteforme")]
public async Task<IActionResult> DeleteForMe(Guid id)
{
    await _chatService.DeleteForMeAsync(id,_currentUserService.UserId);

    return Ok();
}

}