using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductsService.ContractTests;

public class ProductsApiContractTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    [Fact]
    public async Task GetProducts_ReturnsDataArray()
    {
        var response = await _client.GetAsync("/products");
        response.EnsureSuccessStatusCode();

        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.True(doc.RootElement.TryGetProperty("data", out var data));
        Assert.Equal(JsonValueKind.Array, data.ValueKind);
        Assert.True(data.GetArrayLength() >= 3);
    }

    [Fact]
    public async Task GetProducts_ProductSchemaHasAllFields()
    {
        var response = await _client.GetAsync("/products");
        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var product = doc.RootElement.GetProperty("data")[0];

        string[] requiredFields = ["id", "name", "type", "minAmount", "maxAmount",
            "minTenureMonths", "maxTenureMonths",
            "profitRatePercent", "earlyClosureFeePercent", "adminFeePercent",
            "description", "keySellingPoint", "isActive"];

        foreach (var field in requiredFields)
            Assert.True(product.TryGetProperty(field, out _), $"Missing field: {field}");
    }

    [Fact]
    public async Task GetProductById_ReturnsDataObject()
    {
        var listResponse = await _client.GetAsync("/products");
        var listDoc = await JsonDocument.ParseAsync(await listResponse.Content.ReadAsStreamAsync());
        var firstId = listDoc.RootElement.GetProperty("data")[0].GetProperty("id").GetString();

        var response = await _client.GetAsync($"/products/{firstId}");
        response.EnsureSuccessStatusCode();

        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.True(doc.RootElement.TryGetProperty("data", out var data));
        Assert.Equal(JsonValueKind.Object, data.ValueKind);
    }

    [Fact]
    public async Task GetProductById_NotFound_ReturnsProblemDetails()
    {
        var response = await _client.GetAsync($"/products/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        Assert.True(doc.RootElement.TryGetProperty("status", out var status));
        Assert.Equal(404, status.GetInt32());
        Assert.True(doc.RootElement.TryGetProperty("title", out _));
    }

    [Fact]
    public async Task GetProducts_BridgeNowSeedDataCorrect()
    {
        var response = await _client.GetAsync("/products?type=BridgeNow");
        var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var bridgeNow = doc.RootElement.GetProperty("data")[0];

        Assert.Equal(27m, bridgeNow.GetProperty("profitRatePercent").GetDecimal());
        Assert.Equal(0m, bridgeNow.GetProperty("earlyClosureFeePercent").GetDecimal());
        Assert.Equal(0.5m, bridgeNow.GetProperty("adminFeePercent").GetDecimal());
        Assert.Equal(4000m, bridgeNow.GetProperty("minAmount").GetDecimal());
        Assert.Equal(30000m, bridgeNow.GetProperty("maxAmount").GetDecimal());
    }
}
