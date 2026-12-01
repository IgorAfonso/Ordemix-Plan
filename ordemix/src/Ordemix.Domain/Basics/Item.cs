using Ordemix.Domain.Common;

namespace Ordemix.Domain.Basics;

public sealed class Item
{
    public const int CodeMaxLength = 40;
    public const int NameMaxLength = 200;
    public const int UnitMaxLength = 20;

    private Item()
    {
        Code = "";
        Name = "";
        UnitOfMeasure = "";
        CodeKey = "";
        NameSearch = "";
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public ItemType Type { get; private set; }
    public string UnitOfMeasure { get; private set; }
    public bool IsActive { get; private set; }
    public string CodeKey { get; private set; }
    public string NameSearch { get; private set; }

    public static string ToCodeKey(string code) => code.Trim().ToUpperInvariant();

    public static string ToNameSearch(string name) => name.Trim().ToLowerInvariant();

    public static DomainResult<Item> Create(
        Guid id,
        Guid companyId,
        string? code,
        string? name,
        ItemType type,
        string? unitOfMeasure)
    {
        var refusal = ValidateCode(code) ?? ValidateName(name) ?? ValidateUnit(unitOfMeasure);
        if (refusal is not null)
            return DomainResult<Item>.Refuse(refusal.Value);

        var trimmedCode = code!.Trim();
        var trimmedName = name!.Trim();
        return DomainResult<Item>.Ok(new Item
        {
            Id = id,
            CompanyId = companyId,
            Code = trimmedCode,
            Name = trimmedName,
            Type = type,
            UnitOfMeasure = unitOfMeasure!.Trim(),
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

    public DomainResult<Item> ChangeDetails(string? name, ItemType type, string? unitOfMeasure)
    {
        var refusal = ValidateName(name) ?? ValidateUnit(unitOfMeasure);
        if (refusal is not null)
            return DomainResult<Item>.Refuse(refusal.Value);

        var trimmedName = name!.Trim();
        Name = trimmedName;
        NameSearch = ToNameSearch(trimmedName);
        Type = type;
        UnitOfMeasure = unitOfMeasure!.Trim();
        return DomainResult<Item>.Ok(this);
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

    private static DomainRefusal? ValidateUnit(string? unitOfMeasure)
    {
        if (string.IsNullOrWhiteSpace(unitOfMeasure))
            return DomainRefusal.MissingUnit;

        return unitOfMeasure.Trim().Length > UnitMaxLength ? DomainRefusal.UnitTooLong : null;
    }
}
