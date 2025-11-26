using MediatR;

namespace Auth.Application.Handlers.Commands.Auth.ChangePassword;

public sealed record ChangePasswordCommand(Guid UserId, string OldPassword, string NewPassword) : IRequest;
