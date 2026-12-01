using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Ordemix.Domain.Basics;
using Ordemix.Domain.ProductEngineering;
using Ordemix.Domain.ProductionOrders;
using Ordemix.Infrastructure.Persistence;

namespace Ordemix.Integration.Tests;

public class LookupPerformanceTests
{
    [Fact]
    public async Task A_known_code_lookup_finishes_within_three_seconds_after_the_volume_seed()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<OrdemixDbContext>();
            var component = Item.Create(Guid.CreateVersion7(), DevelopmentSeed.CompanyAId, "CP-BASE", "Parafuso", ItemType.Component, "un").Value!;
            db.Items.Add(component);
            Item? known = null;
            for (var index = 0; index < 1000; index++)
            {
                var item = Item.Create(
                    Guid.CreateVersion7(),
                    DevelopmentSeed.CompanyAId,
                    $"IT-{index:D4}",
                    $"Item {index}",
                    index < 500 ? ItemType.ManufacturedProduct : ItemType.RawMaterial,
                    "un").Value!;
                db.Items.Add(item);
                if (index < 500)
                {
                    db.StructureLines.Add(StructureLine.Create(Guid.CreateVersion7(), DevelopmentSeed.CompanyAId, item.Id, component.Id, 1m).Value!);
                }

                if (index == 321)
                    known = item;
            }

            for (var index = 0; index < 2000; index++)
            {
                var order = ProductionOrder.OpenDraft(
                    Guid.CreateVersion7(),
                    DevelopmentSeed.CompanyAId,
                    known!.Id,
                    known.Code,
                    known.Name,
                    known.Type,
                    known.UnitOfMeasure,
                    1m,
                    null,
                    null,
                    null,
                    DateTime.UtcNow).Value!;
                order.AssignCode($"OP-{index + 1:D6}");
                db.ProductionOrders.Add(order);
            }

            await db.SaveChangesAsync();
        }

        var watch = Stopwatch.StartNew();
        var response = await client.GetAsync("/api/items?term=IT-0321");
        watch.Stop();
        using var body = await ApiClient.ReadAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(body.RootElement.GetProperty("data").EnumerateArray(), row => row.GetProperty("code").GetString() == "IT-0321");
        Assert.True(watch.Elapsed < TimeSpan.FromSeconds(3));
    }
}
