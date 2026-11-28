namespace DevLabBlog.Application.Services.Interfaces;

/// <summary>
///     Сервис для работы со статьями
/// </summary>
public interface IArticleService
{
    /// <summary>
    ///     Создать статью
    /// </summary>
    /// <param name="name">Название</param>
    /// <param name="tagIds">Список тэгов</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Идентификатор созданного объекта</returns>
    Task<Guid> CreateAsync(string name,
        IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Обновить статью
    /// </summary>
    /// <param name="id">Идентификатор</param>
    /// <param name="name">Название статьи</param>
    /// <param name="tagIds">Список тэгов</param>
    /// <param name="cancellationToken"></param>
    Task UpdateAsync(Guid id,
        string name,
        IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default);
}