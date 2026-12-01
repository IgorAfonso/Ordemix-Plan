using Ordemix.Domain.Common;

namespace Ordemix.Domain.Basics;

public sealed class ProductionResource
{
    public const int CodeMaxLength = 40;
    public const int NameMaxLength = 200;

    private ProductionResource()
    {
        Code = "";
        Name = "";
        CodeKey = "";
        NameSearch = "";
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public Guid ProductionLineId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }
    public string CodeKey { get; private set; }
    public string NameSearch { get; private set; }

    public static string ToCodeKey(string code) => code.Trim().ToUpperInvariant();

    public static DomainResult<ProductionResource> Create(
        Guid id,
        Guid companyId,
        Guid productionLineId,
        string? code,
        string? name)
    {
        if (productionLineId == Guid.Empty)
            return DomainResult<ProductionResource>.Refuse(DomainRefusal.ResourceLineInactive);

        var refusal = ValidateCode(code) ?? ValidateName(name);
        if (refusal is not null)
            return DomainResult<ProductionResource>.Refuse(refusal.Value);

        var trimmedCode = code!.Trim();
        var trimmedName = name!.Trim();
        return DomainResult<ProductionResource>.Ok(new ProductionResource
        {
            Id = id,
            CompanyId = companyId,
            ProductionLineId = productionLineId,
            Code = trimmedCode,
            Name = trimmedName,
            IsActive = true,
            CodeKey = ToCodeKey(trimmedCode),
            NameSearch = trimmedName.ToLowerInvariant()
        });
    }

    public DomainRefusal? RejectCodeChange(string? requestedCode)
    {
        if (string.IsNullOrWhiteSpace(requestedCode))
            return null;

        return ToCodeKey(requestedCode) == CodeKey ? null : DomainRefusal.ImmutableCode;
    }

    public DomainResult<ProductionResource> Move(Guid productionLineId, string? name)
    {
        if (productionLineId == Guid.Empty)
            return DomainResult<ProductionResource>.Refuse(DomainRefusal.ResourceLineInactive);

        var refusal = ValidateName(name);
        if (refusal is not null)
            return DomainResult<ProductionResource>.Refuse(refusal.Value);

        var trimmedName = name!.Trim();
        ProductionLineId = productionLineId;
        Name = trimmedName;
        NameSearch = trimmedName.ToLowerInvariant();
        return DomainResult<ProductionResource>.Ok(this);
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
