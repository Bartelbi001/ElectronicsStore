using ElectronicsStore.Domain.Products;

namespace ElectronicsStore.UnitTests.Products;

public sealed class SkuTests
{
    [Fact]
    public void From_WhenValueContainsOuterSpaces_ShouldTrimValue()
    {
        // Arrange
        var value = " APPLE-I15_128 ";
        
        // Act
        var sku = Sku.From(value);
        
        // Assert
        Assert.Equal("APPLE-I15_128", sku.Value);
    }

    [Fact]
    public void From_WhenValueIsLowercase_ShouldUppercaseValue()
    {
        // Arrange
        var value = "apple-i15_128";
        
        // Act
        var sku = Sku.From(value);
        
        // Assert
        Assert.Equal("APPLE-I15_128", sku.Value);
    }

    [Fact]
    public void From_WhenValueConsistsOf64Characters_ShouldCreateValue()
    {
        // Arrange
        var value = new string('A', 64);
        
        // Act
        var sku = Sku.From(value);
        
        // Assert
        Assert.Equal(64, sku.Value.Length);
    }
    
    [Fact]
    public void From_WhenValuesNormalizeToSameSku_ShouldReturnEqualSkus()
    {
        // Arrange
        var firstValue = "apple-i15_128";
        var secondValue = "APPLE-I15_128";
        
        // Act
        var skuFromFirstValue = Sku.From(firstValue);
        var skuFromSecondValue = Sku.From(secondValue);

        // Assert
        Assert.Equal(skuFromFirstValue, skuFromSecondValue);
    }
    
    [Fact]
    public void From_WhenValueIsNull_ShouldThrowArgumentException()
    {
        // Arrange
        string? value = null;
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }
    
    [Fact]
    public void From_WhenValueIsEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
        
    }

    [Fact]
    public void From_WhenValueIsWhitespace_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "      ";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void From_WhenValueConsistsOf65Characters_ShouldThrowArgumentException()
    {
        // Arrange
        string value = new string('A', 65);
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void From_WhenValueContainsInvalidCharacter_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "APPLE-I1@5_128";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }
    
    [Fact]
    public void From_WhenValueStartsWithSeparator_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "_APPLE-I15_128";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void From_WhenValueEndsWithSeparator_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "APPLE-I15_128_";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }

    [Fact]
    public void From_WhenValueContainsConsecutiveDelimiters_ShouldThrowArgumentException()
    {
        // Arrange
        string value = "APPLE-I15_-128";
        
        // Act
        var exception = Assert.Throws<ArgumentException>(
            () => Sku.From(value));
        
        // Assert
        Assert.Equal("value", exception.ParamName);
    }
}