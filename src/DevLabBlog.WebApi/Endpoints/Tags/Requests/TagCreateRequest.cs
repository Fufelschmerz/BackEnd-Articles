using FluentValidation;

namespace DevLabBlog.WebApi.Endpoints.Tags.Requests;

/// <summary>
///     Запрос для создания тэга
/// </summary>
public sealed record TagCreateRequest
{
    /// <summary>
    ///     Название тэга
    /// </summary>
    public required string Name { get; init; }
}

internal sealed class TagCreateRequestValidator : AbstractValidator<TagCreateRequest>
{
    public TagCreateRequestValidator()
    {
        RuleFor(x => x.Name).MaximumLength(255);
    }
}