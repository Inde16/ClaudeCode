using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItems;

public record GetTodoItemsQuery : IRequest<IEnumerable<TodoItemDto>>;
