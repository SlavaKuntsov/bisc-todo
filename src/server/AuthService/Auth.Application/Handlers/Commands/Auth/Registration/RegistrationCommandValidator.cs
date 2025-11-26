using FluentValidation;

namespace Auth.Application.Handlers.Commands.Auth.Registration;

public class RegistrationCommandValidator : AbstractValidator<RegistrationCommand>
{
	public RegistrationCommandValidator()
	{
		RuleFor(x => x.Email)
			.NotEmpty()
			.WithMessage("Email is required.")
			.EmailAddress()
			.WithMessage("Email is not a valid email addres.");

		RuleFor(x => x.Password)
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

		RuleFor(x => x.FirstName)
			.NotEmpty()
			.WithMessage("FirstName is required.")
			.MaximumLength(100)
			.WithMessage("FirstName is too long.");

		RuleFor(x => x.LastName)
			.NotEmpty()
			.WithMessage("LastName is required.")
			.MaximumLength(100)
			.WithMessage("LastName is too long.");
	}
}
