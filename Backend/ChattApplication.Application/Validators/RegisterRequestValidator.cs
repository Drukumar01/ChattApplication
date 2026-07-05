using ChattApplication.Application.DTOs;
using FluentValidation;



namespace ChattApplication.Application.Validators;


public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Username is required.")
            .MinimumLength(3).WithMessage("Username must be at least 3 characters.")
            .MaximumLength(30).WithMessage("Username must be at most 30 characters.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores.");


    RuleFor(x => x.Email)
        .NotEmpty().WithMessage("Email is required.")
        .EmailAddress().WithMessage("A valid email address is required.");

    RuleFor(x => x.Password)
        .NotEmpty().WithMessage("Password is required.")
        .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
        .MaximumLength(100).WithMessage("Password must be at most 100 characters.")
        .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
        .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
        .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
        .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

    RuleFor(x => x.ConfirmPassword)
        .Equal(x => x.Password).WithMessage("Passwords do not match.");

    RuleFor(x => x.FirstName)
        .NotEmpty().WithMessage("First name is required.")
        .MaximumLength(50).WithMessage("First name must be at most 50 characters.");

    RuleFor(x => x.LastName)
        .NotEmpty().WithMessage("Last name is required.")
        .MaximumLength(50).WithMessage("Last name must be at most 50 characters.");
}

}


public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.");


    RuleFor(x => x.Password)
        .NotEmpty().WithMessage("Password is required.");
}

}


public class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.ChatId)
            .NotEmpty().WithMessage("Chat ID is required.");


    RuleFor(x => x.Content)
        .NotEmpty().WithMessage("Message content is required.")
        .MaximumLength(5000).WithMessage("Message must be at most 5000 characters.");
}

}


public class CreateChatRequestValidator : AbstractValidator<CreateChatRequest>
{
    public CreateChatRequestValidator()
    {
        RuleFor(x => x.MemberIds)
            .NotEmpty().WithMessage("At least one member is required.");


    When(x => x.IsGroupChat, () =>
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Group chat name is required.")
            .MaximumLength(100).WithMessage("Chat name must be at most 100 characters.");
    });
}

}