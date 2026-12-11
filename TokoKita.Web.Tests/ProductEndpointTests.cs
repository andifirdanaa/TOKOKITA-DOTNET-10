
using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

using TokoKita.Core.DTOs;

using Xunit;

namespace TokoKita.Web.Tests;

public class ProductEndpointTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public ProductEndpointTests(
        CustomWebApplicationFactory factory)
    {
        factory.InitializeDatabase();

        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri(
                    "https://localhost"
                ),

                AllowAutoRedirect = false
            }
        );
    }

    [Fact]
    public async Task
        Get_Product_By_Id_Returns_200_And_Product_Data()
    {
        // =====================================
        // ARRANGE
        // =====================================

        const int productId = 1;

        // =====================================
        // ACT
        // =====================================

        var response = await _client.GetAsync(
            $"/api/products/{productId}"
        );

        // =====================================
        // ASSERT STATUS CODE
        // =====================================

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        // =====================================
        // ASSERT RESPONSE BODY
        // =====================================

        var product = await response.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);

        Assert.Equal(1, product.Id);

        Assert.Equal("Laptop", product.Name);

        Assert.Equal("Elektronik", product.Category);

        Assert.Equal(7500000m, product.Price);

        Assert.Equal(10, product.Stock);
    }
}
