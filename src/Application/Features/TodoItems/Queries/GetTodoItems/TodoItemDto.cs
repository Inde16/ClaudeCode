namespace CleanArchitecture.Application.Features.TodoItems.Queries.GetTodoItems;

public record TodoItemDto(
    int Id,
    string Title,
    string? Note,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime? CompletedAt);
