using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.CreateTodoItem;

public record CreateTodoItemCommand(string Title, string? Note) : IRequest<int>;
