using CleanArchitecture.Application.Common.Exceptions;
using CleanArchitecture.Application.Common.Interfaces;
using CleanArchitecture.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Application.Features.TodoItems.Commands.UpdateTodoItem;

public class UpdateTodoItemCommandHandler : IRequestHandler<UpdateTodoItemCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateTodoItemCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateTodoItemCommand request, CancellationToken cancellationToken)
    {
        var item = await _context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(TodoItem), request.Id);

        item.Title = request.Title;
        item.Note = request.Note;

        if (!item.IsCompleted && request.IsCompleted)
            item.CompletedAt = DateTime.UtcNow;
        else if (item.IsCompleted && !request.IsCompleted)
            item.CompletedAt = null;

        item.IsCompleted = request.IsCompleted;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
