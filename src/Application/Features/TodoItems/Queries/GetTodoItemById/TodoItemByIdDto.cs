namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItemById;

public record TodoItemByIdDto(
    int Id,
    string Title,
    string? Note,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime? CompletedAt);
