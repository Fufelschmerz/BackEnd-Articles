namespace DevLabBlog.WebApi.Endpoints.Articles.Requests;

/// <summary>
///     Запрос для создания статьи
/// </summary>
public sealed record ArticleCreateRequest
{
    //TODO: валидация что список тэгов не пустой
    //TODO: валидация максимальной длины имени статьи

    /// <summary>
    ///     Название статьи
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    ///     Идентификаторы тэгов
    /// </summary>
    public required IReadOnlyList<Guid> TagIds { get; init; }
}