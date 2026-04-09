using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItemById;

public record GetTodoItemByIdQuery(int Id) : IRequest<TodoItemByIdDto>;
