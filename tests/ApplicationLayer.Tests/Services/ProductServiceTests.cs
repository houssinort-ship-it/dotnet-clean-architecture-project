using ApplicationLayer.DTOs;
using ApplicationLayer.Exceptions;
using ApplicationLayer.Services;
using ApplicationLayer.Tests.Fakes;
using DomainLayer.Exceptions;

namespace ApplicationLayer.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsEveryProduct()
    {
        var repository = new FakeProductRepository(
            FakeProductRepository.Existing(1, "Laptop"),
            FakeProductRepository.Existing(2, "Phone"));
        var service = new ProductService(repository);

        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Collection(result,
            p => Assert.Equal("Laptop", p.Name),
            p => Assert.Equal("Phone", p.Name));
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsMappedDto()
    {
        var service = new ProductService(new FakeProductRepository(FakeProductRepository.Existing(7, "Desk", 300m, 4)));

        var result = await service.GetByIdAsync(7);

        Assert.Equal(7, result.Id);
        Assert.Equal("Desk", result.Name);
        Assert.Equal(300m, result.Price);
        Assert.Equal(4, result.Stock);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductIsMissing_ThrowsNotFound()
    {
        var service = new ProductService(new FakeProductRepository());

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(42));
    }

    [Fact]
    public async Task CreateAsync_PersistsValidProduct()
    {
        var repository = new FakeProductRepository();
        var service = new ProductService(repository);

        var created = await service.CreateAsync(new CreateProductDto
        {
            Name = "  Monitor  ",
            Description = "27 inch",
            Price = 349.99m,
            Stock = 12
        });

        Assert.Single(repository.Items);
        Assert.Equal("Monitor", created.Name); // trimmed by the domain
        Assert.Equal(349.99m, created.Price);
    }

    [Fact]
    public async Task CreateAsync_WithNonPositivePrice_ThrowsDomainException()
    {
        var service = new ProductService(new FakeProductRepository());

        await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(new CreateProductDto
        {
            Name = "Freebie",
            Price = 0m,
            Stock = 1
        }));
    }

    [Fact]
    public async Task UpdateAsync_WhenProductExists_AppliesNewValues()
    {
        var repository = new FakeProductRepository(FakeProductRepository.Existing(1, "Old", 10m, 1));
        var service = new ProductService(repository);

        await service.UpdateAsync(1, new UpdateProductDto { Name = "New", Price = 99m, Stock = 5 });

        var updated = await repository.GetByIdAsync(1);
        Assert.NotNull(updated);
        Assert.Equal("New", updated!.Name);
        Assert.Equal(99m, updated.Price);
        Assert.Equal(5, updated.Stock);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductIsMissing_ThrowsNotFound()
    {
        var service = new ProductService(new FakeProductRepository());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.UpdateAsync(99, new UpdateProductDto { Name = "Ghost", Price = 1m, Stock = 0 }));
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_RemovesIt()
    {
        var repository = new FakeProductRepository(FakeProductRepository.Existing(3));
        var service = new ProductService(repository);

        await service.DeleteAsync(3);

        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task DeleteAsync_WhenProductIsMissing_ThrowsNotFound()
    {
        var service = new ProductService(new FakeProductRepository());

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(123));
    }
}
