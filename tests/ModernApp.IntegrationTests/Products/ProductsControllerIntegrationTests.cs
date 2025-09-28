using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ModernApp.Infrastructure.Data;
using System.Net.Http.Json;
using Xunit;

namespace ModernApp.IntegrationTests.Products;

public class ProductsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ProductsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor != null)
                    services.Remove(descriptor);

                // Add in-memory database
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("InMemoryDbForTesting");
                });
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnProducts_WhenCalled()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        // Add test data
        context.Products.Add(new ModernApp.Core.Entities.Product
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            SKU = "TEST-001",
            StockQuantity = 10,
            Category = "Test",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });
        await context.SaveChangesAsync();

        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var products = await response.Content.ReadFromJsonAsync<ModernApp.Application.DTOs.ProductDto[]>();
        products.Should().NotBeNull();
        products!.Length.Should().BeGreaterThan(0);
    }
}
