using CleanArchitecture.Application.Features.TodoItems.Commands.CreateTodoItem;
using CleanArchitecture.Application.Features.TodoItems.Commands.DeleteTodoItem;
using CleanArchitecture.Application.Features.TodoItems.Commands.UpdateTodoItem;
using CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItemById;
using CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItems;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
    private readonly ISender _sender;

    public TodoItemsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTodoItemsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetTodoItemByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTodoItemCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoItemBody body, CancellationToken cancellationToken)
    {
        await _sender.Send(new UpdateTodoItemCommand(id, body.Title, body.Note, body.IsCompleted), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteTodoItemCommand(id), cancellationToken);
        return NoContent();
    }
}

public record UpdateTodoItemBody(string Title, string? Note, bool IsCompleted);
