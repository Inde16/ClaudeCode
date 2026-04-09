using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItemById;

public class GetTodoItemByIdQueryHandler : IRequestHandler<GetTodoItemByIdQuery, TodoItemByIdDto>
{
    private readonly IApplicationDbContext _context;

    public GetTodoItemByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TodoItemByIdDto> Handle(GetTodoItemByIdQuery request, CancellationToken cancellationToken)
    {
        var item = await _context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TodoItem), request.Id);

        return new TodoItemByIdDto(item.Id, item.Title, item.Note, item.IsCompleted, item.CreatedAt, item.CompletedAt);
    }
}
