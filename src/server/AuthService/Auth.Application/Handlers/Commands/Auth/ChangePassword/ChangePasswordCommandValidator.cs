using FluentValidation;

namespace Auth.Application.Handlers.Commands.Auth.ChangePassword;

public class ChangePasswordCommandValidator : AbstractValidator<ChangePasswordCommand>
{
	public ChangePasswordCommandValidator()
	{
		RuleFor(x => x.NewPassword)
			.NotEmpty()
			.WithMessage("Password is required.")
			.MinimumLength(8)
			.WithMessage("Password must be at least 8 characters.")
			.Matches("[A-Z]")
			.WithMessage("Password must contain at least one uppercase letter.")
			.Matches("[a-z]")
			.WithMessage("Password must contain at least one lowercase letter.")
			.Matches(@"\d")
			.WithMessage("Password must contain at least one digit.");
		//.Matches(@"[\W_]")
		//.WithMessage("Password must contain at least one special character.");
	}
}