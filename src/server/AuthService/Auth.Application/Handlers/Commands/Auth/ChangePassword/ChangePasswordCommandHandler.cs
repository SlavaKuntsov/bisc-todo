using Auth.Application.Abstractions;
using Auth.Infrastructure.Auth.Abstractions;
using Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Commands.Auth.ChangePassword;

public sealed class ChangePasswordCommandHandler(
	IApplicationDbContext dbContext,
	IPasswordHashService passwordHashService,
	IValidator<ChangePasswordCommand> validator)
	: IRequestHandler<ChangePasswordCommand>
{
	public async Task Handle(ChangePasswordCommand request, CancellationToken ct = default)
	{
		var existUser = await dbContext.Users
			.Where(u => u.Id == request.UserId)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"User with id {request.UserId} doesn't exist.");

		var isCorrect = passwordHashService.Verify(request.OldPassword, existUser.PasswordHash);

		if (!isCorrect)
			throw new UnauthorizedAccessException("Incorrect password.");

		var validation = await validator.ValidateAsync(request, ct);
		if (!validation.IsValid)
			throw new ValidationException(validation.Errors);

		existUser.PasswordHash = passwordHashService.Generate(request.NewPassword);

		await dbContext.SaveChangesAsync(ct);
	}
}