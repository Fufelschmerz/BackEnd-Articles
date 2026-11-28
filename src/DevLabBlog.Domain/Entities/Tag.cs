using DevLabBlog.Domain.Common.Interfaces;

namespace DevLabBlog.Domain.Entities;

/// <summary>
///     Тэг
/// </summary>
public sealed class Tag : IEntity
{
    public Guid Id { get; init; }

    public required string Name { get; init; }

    public string NormalizedName => Name.ToLowerInvariant()
        .Replace(" ", string.Empty, StringComparison.InvariantCulture)
        .Trim();
}