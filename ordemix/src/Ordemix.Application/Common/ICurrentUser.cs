namespace Ordemix.Application.Common;

public interface ICurrentUser
{
    Guid UserId { get; }
    Guid CompanyId { get; }
}
