namespace ElectronicsStore.Domain.Categories;

public readonly record struct CategoryId
{
    public Guid Value { get; }
    
    private CategoryId(Guid value) => Value = value;
    
    public static CategoryId New() => new(Guid.NewGuid());

    public static CategoryId From(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException(
                "CategoryId cannot be empty.", 
                nameof(value));
        }
        
        return new CategoryId(value);
    }
    
    public bool IsEmpty => Value == Guid.Empty;
}