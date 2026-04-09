using MediatR;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.DeleteTodoItem;

public record DeleteTodoItemCommand(int Id) : IRequest;
