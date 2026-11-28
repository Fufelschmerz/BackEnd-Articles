using FluentValidation;

namespace DevLabBlog.WebApi.Endpoints.Tags.Requests;

/// <summary>
///     Запрос для поиска тэгов
/// </summary>
public sealed record TagGetListRequest
{
    /// <summary>
    ///     Название искомого тэга
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    ///     Количество тэгов
    /// </summary>
    public int? Count { get; init; } = 10;
}

internal sealed class TagGetListRequestValidator : AbstractValidator<TagGetListRequest>
{
    public TagGetListRequestValidator()
    {
        RuleFor(x => x.Name).MaximumLength(255);
        // RuleFor(x => x.Count).LessThanOrEqualTo(1000);
    }
}