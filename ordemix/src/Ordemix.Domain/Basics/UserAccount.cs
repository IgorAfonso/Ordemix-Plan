using Ordemix.Domain.Common;

namespace Ordemix.Domain.Basics;

public sealed class UserAccount
{
    public const int NameMaxLength = 200;
    public const int EmailMaxLength = 200;

    private UserAccount()
    {
        Name = "";
        Email = "";
        PasswordHash = "";
    }

    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }

    public static DomainResult<UserAccount> Create(Guid id, Guid companyId, string? name, string? email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.", nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(name))
            return DomainResult<UserAccount>.Refuse(DomainRefusal.MissingName);

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        var trimmedName = name.Trim();
        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (trimmedName.Length > NameMaxLength)
            return DomainResult<UserAccount>.Refuse(DomainRefusal.NameTooLong);
        if (normalizedEmail.Length > EmailMaxLength)
            return DomainResult<UserAccount>.Refuse(DomainRefusal.EmailTooLong);

        return DomainResult<UserAccount>.Ok(new UserAccount
        {
            Id = id,
            CompanyId = companyId,
            Name = trimmedName,
            Email = normalizedEmail,
            PasswordHash = passwordHash
        });
    }
}
