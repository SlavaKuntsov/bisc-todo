using Auth.Application.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Commands.Auth.Unauthorize;

public sealed class UnauthorizeCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<UnauthorizeCommand>
{
	public async Task Handle(UnauthorizeCommand request, CancellationToken ct = default)
	{
		await dbContext.RefreshTokens
			.Where(i => i.Id == request.Id)
			.ExecuteUpdateAsync(s => s.SetProperty(t => t.IsRevoked, true), ct);
	}
}