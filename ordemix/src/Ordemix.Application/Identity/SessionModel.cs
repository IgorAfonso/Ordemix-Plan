namespace Ordemix.Application.Identity;

public sealed record SessionModel(Guid UserId, string Name, Guid CompanyId);
