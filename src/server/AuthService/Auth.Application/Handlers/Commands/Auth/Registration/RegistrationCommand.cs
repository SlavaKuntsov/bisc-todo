using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Commands.Auth.Registration;

public sealed record RegistrationCommand(
	string Email,
	string Password,
	string FirstName,
	string LastName) : IRequest<TokensDto>;
