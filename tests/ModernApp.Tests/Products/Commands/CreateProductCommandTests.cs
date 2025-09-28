using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ModernApp.Application.Products.Commands.CreateProduct;
using ModernApp.Infrastructure.Data;
using Xunit;

namespace ModernApp.Tests.Products.Commands;

public class CreateProductCommandTests
{
    [Fact]
    public async Task Handle_ShouldCreateProduct_WhenValidCommand()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new ApplicationDbContext(options);
        var mapper = new AutoMapper.Mapper(new AutoMapper.MapperConfiguration(cfg =>
            cfg.AddProfile<ModernApp.Application.Common.Mappings.MappingProfile>()));

        var handler = new CreateProductCommandHandler(context, mapper);

        var command = new CreateProductCommand
        {
            Name = "Test Product",
            Description = "Test Description",
            Price = 99.99m,
            SKU = "TEST-001",
            StockQuantity = 10,
            Category = "Test",
            IsActive = true
        };

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(command.Name);
        result.Price.Should().Be(command.Price);
        result.SKU.Should().Be(command.SKU);

        var productInDb = await context.Products.FirstOrDefaultAsync(p => p.SKU == command.SKU);
        productInDb.Should().NotBeNull();
        productInDb!.Name.Should().Be(command.Name);
    }
}
