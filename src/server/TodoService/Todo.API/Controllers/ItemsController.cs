using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLibrary.Domain.Contracts;
using SharedLibrary.Domain.Enums;
using SharedLibrary.Utilities.Abstractions;
using Todo.API.Contracts;
using Todo.Application.Handlers.Commands.Items.CreateItem;
using Todo.Application.Handlers.Commands.Items.DeleteItem;
using Todo.Application.Handlers.Commands.Items.UpdateItem;
using Todo.Application.Handlers.Queries.Items.GetItemById;
using Todo.Application.Handlers.Queries.Items.GetItems;
using Todo.Domain.Entities;

namespace Todo.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ItemsController(IMediator mediator, ICookieService cookieService) : ControllerBase
{
	[HttpGet]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Get(CancellationToken ct = default)
	{
		var (userId, userRole) = cookieService.GetUserFromClaims(User);

		var items = await mediator.Send(new GetItemsQuery(userId, userRole), ct);
		return Ok(new ApiResponse<IList<Item>>(items));
	}

	[HttpGet("{id:guid}")]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Get([FromRoute] Guid id, CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		var item = await mediator.Send(new GetItemByIdQuery(id, userId), ct);
		return Ok(new ApiResponse<Item>(item));
	}

	[HttpPost]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Create(CreateItemRequest request, CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		var id = await mediator.Send(new CreateItemCommand(
			userId,
			request.Title,
			request.Description,
			request.Status), ct);
		return Ok(new ApiResponse<Guid>(id));
	}

	[HttpPatch]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Update(UpdateItemRequest request, CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		var item = await mediator.Send(new UpdateItemCommand(
			userId,
			request.Id,
			request.Title,
			request.Description,
			request.Status), ct);
		return Ok(new ApiResponse<Item>(item));
	}

	[HttpDelete("{id:guid}")]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		await mediator.Send(new DeleteItemCommand(id, userId), ct);
		return NoContent();
	}
}
