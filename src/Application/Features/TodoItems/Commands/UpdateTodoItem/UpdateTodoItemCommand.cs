using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.UpdateTodoItem;

public record UpdateTodoItemCommand(int Id, string Title, string? Note, bool IsCompleted) : IRequest;
