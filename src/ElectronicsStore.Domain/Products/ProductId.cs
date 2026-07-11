namespace ElectronicsStore.Domain.Products;

public readonly record struct ProductId
{
    public Guid Value { get; }
    
    private ProductId(Guid value)
    {
        Value = value;
    }
    
    public static ProductId New() => new(Guid.NewGuid());

    public static ProductId From(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID cannot be empty.",
                nameof(value));
        }
        
        return new ProductId(value);
    }
    
    public bool IsEmpty => Value == Guid.Empty;
}