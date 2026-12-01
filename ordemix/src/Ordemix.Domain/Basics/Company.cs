using Ordemix.Domain.Common;

namespace Ordemix.Domain.Basics;

public sealed class Company
{
    public const int NameMaxLength = 200;

    private Company()
    {
        Name = "";
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }

    public static DomainResult<Company> Create(Guid id, string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return DomainResult<Company>.Refuse(DomainRefusal.MissingName);

        var trimmed = name.Trim();
        if (trimmed.Length > NameMaxLength)
            return DomainResult<Company>.Refuse(DomainRefusal.NameTooLong);

        return DomainResult<Company>.Ok(new Company
        {
            Id = id,
            Name = trimmed
        });
    }
}
