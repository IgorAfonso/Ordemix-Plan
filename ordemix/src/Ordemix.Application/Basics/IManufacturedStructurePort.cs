namespace Ordemix.Application.Basics;

public interface IManufacturedStructurePort
{
    Task RemoveCurrentStructureAsync(Guid parentItemId, CancellationToken cancellationToken);
}
