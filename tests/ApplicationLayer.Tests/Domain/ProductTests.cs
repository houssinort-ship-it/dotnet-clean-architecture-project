using DomainLayer.Entities;
using DomainLayer.Exceptions;

namespace ApplicationLayer.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void Create_WithValidValues_NormalizesInput()
    {
        var product = Product.Create("  Tablet  ", "   ", 500m, 3);

        Assert.Equal("Tablet", product.Name);
        Assert.Null(product.Description); // whitespace-only description becomes null
        Assert.Equal(500m, product.Price);
        Assert.Equal(3, product.Stock);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithoutName_Throws(string name)
    {
        Assert.Throws<DomainException>(() => Product.Create(name, null, 10m, 1));
    }

    [Fact]
    public void Create_WithTooLongName_Throws()
    {
        var name = new string('a', Product.MaxNameLength + 1);

        Assert.Throws<DomainException>(() => Product.Create(name, null, 10m, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1_000_001)]
    public void Create_WithOutOfRangePrice_Throws(decimal price)
    {
        Assert.Throws<DomainException>(() => Product.Create("Valid", null, price, 1));
    }

    [Fact]
    public void Create_WithNegativeStock_Throws()
    {
        Assert.Throws<DomainException>(() => Product.Create("Valid", null, 10m, -1));
    }

    [Fact]
    public void UpdateDetails_WithInvalidPrice_KeepsPreviousValues()
    {
        var product = Product.Create("Original", null, 50m, 2);

        Assert.Throws<DomainException>(() => product.UpdateDetails("Changed", null, -5m, 2));

        Assert.Equal("Original", product.Name);
        Assert.Equal(50m, product.Price);
    }

    [Fact]
    public void Rehydrate_RestoresIdentity()
    {
        var product = Product.Rehydrate(12, "Seeded", null, 1m, 0);

        Assert.Equal(12, product.Id);
        Assert.Equal("Seeded", product.Name);
    }
}
