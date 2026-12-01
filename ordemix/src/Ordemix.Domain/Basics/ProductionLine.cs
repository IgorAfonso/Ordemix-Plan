using Ordemix.Domain.Common;

namespace Ordemix.Domain.Basics;

public sealed class ProductionLine
{
    public const int CodeMaxLength = 40;
    public const int NameMaxLength = 200;

    private ProductionLine()
    {
        Code = "";
        Name = "";
        CodeKey = "";
        NameSearch = "";
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }
    public string CodeKey { get; private set; }
    public string NameSearch { get; private set; }

    public static string ToCodeKey(string code) => code.Trim().ToUpperInvariant();

    public static string ToNameSearch(string name) => name.Trim().ToLowerInvariant();

    public static DomainResult<ProductionLine> Create(Guid id, Guid companyId, string? code, string? name)
    {
        var refusal = ValidateCode(code) ?? ValidateName(name);
        if (refusal is not null)
            return DomainResult<ProductionLine>.Refuse(refusal.Value);

        var trimmedCode = code!.Trim();
        var trimmedName = name!.Trim();
        return DomainResult<ProductionLine>.Ok(new ProductionLine
        {
            Id = id,
            CompanyId = companyId,
            Code = trimmedCode,
            Name = trimmedName,
            IsActive = true,
            CodeKey = ToCodeKey(trimmedCode),
            NameSearch = ToNameSearch(trimmedName)
        });
    }

    public DomainRefusal? RejectCodeChange(string? requestedCode)
    {
        if (string.IsNullOrWhiteSpace(requestedCode))
            return null;

        return ToCodeKey(requestedCode) == CodeKey ? null : DomainRefusal.ImmutableCode;
    }

    public DomainResult<ProductionLine> Rename(string? name)
    {
        var refusal = ValidateName(name);
        if (refusal is not null)
            return DomainResult<ProductionLine>.Refuse(refusal.Value);

        var trimmed = name!.Trim();
        Name = trimmed;
        NameSearch = ToNameSearch(trimmed);
        return DomainResult<ProductionLine>.Ok(this);
    }

    public void Deactivate() => IsActive = false;

    private static DomainRefusal? ValidateCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
            return DomainRefusal.MissingCode;

        return code.Trim().Length > CodeMaxLength ? DomainRefusal.CodeTooLong : null;
    }

    private static DomainRefusal? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return DomainRefusal.MissingName;

        return name.Trim().Length > NameMaxLength ? DomainRefusal.NameTooLong : null;
    }
}
