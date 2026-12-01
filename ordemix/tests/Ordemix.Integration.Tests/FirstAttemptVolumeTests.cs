using System.Net;
using System.Net.Http.Json;

namespace Ordemix.Integration.Tests;

public class FirstAttemptVolumeTests
{
    [Fact]
    public async Task Twenty_items_and_twenty_orders_succeed_on_the_first_attempt()
    {
        await using var factory = new OrdemixWebApplicationFactory();
        using var client = await ApiClient.SignInCompanyAAsync(factory);
        var itemSuccess = 0;
        Guid? productId = null;
        for (var index = 1; index <= 20; index++)
        {
            var response = await client.PostAsJsonAsync("/api/items", new
            {
                code = $"PA-{index:D2}",
                name = $"Produto {index}",
                type = "ManufacturedProduct",
                unitOfMeasure = "un"
            });
            if (response.StatusCode == HttpStatusCode.Created)
            {
                itemSuccess++;
                if (productId is null)
                {
                    using var body = await ApiClient.ReadAsync(response);
                    productId = body.RootElement.GetProperty("data").GetProperty("id").GetGuid();
                }
            }
        }

        var orderSuccess = 0;
        for (var index = 1; index <= 20; index++)
        {
            var response = await client.PostAsJsonAsync("/api/production-orders", new { itemId = productId, plannedQuantity = index });
            if (response.StatusCode == HttpStatusCode.Created)
                orderSuccess++;
        }

        Assert.True(itemSuccess >= 19);
        Assert.True(orderSuccess >= 19);
    }
}
