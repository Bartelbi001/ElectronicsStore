namespace ElectronicsStore.Domain.Products;

public sealed record Sku
{
    private const int MaxLength = 64;
    public string Value { get; }

    private Sku(string value)
    {
        Value = value;
    }

    public static Sku From(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "SKU cannot be null or empty.",
                nameof(value));
        }
        var normalizedValue = value
            .Trim()
            .ToUpperInvariant();

        if (normalizedValue.Length is > MaxLength)
        {
            throw new ArgumentException(
                "SKU cannot exceed 64 characters.",
                nameof(value));
        }
        ValidateCharacters(normalizedValue, nameof(value));
        ValidateSeparators(normalizedValue, nameof(value));

        return new Sku(normalizedValue);
    }
    public override string ToString() => Value;

    private static void ValidateCharacters(
        string normalizedValue,
        string parameterName)
    {
        foreach (var character in normalizedValue)
        {
            if (!IsAllowedCharacter(character))
            {
                throw new ArgumentException(
                    "SKU can contain only Latin characters, digits and '-' or '_' without whitespaces.",
                    parameterName);
            }
        }
    }

    private static void ValidateSeparators(
        string normalizedValue,
        string parameterName)
    {
        for (var i = 0; i < normalizedValue.Length; i++)
        {
            if (!IsSeparator(normalizedValue[i]))
            {
                continue;
            }
            var isFirstCharacter = i == 0;
            var isLastCharacter = i == normalizedValue.Length - 1;

            if (isFirstCharacter || isLastCharacter)
            {
                throw new ArgumentException(
                    "SKU cannot start or end with separator.",
                    parameterName);
            }
            var previousCharacter = normalizedValue[i - 1];
            if (IsSeparator(previousCharacter))
            {
                throw new ArgumentException(
                    "SKU cannot contain two or more separators in a row.",
                    parameterName);
            }
        }
    }
    private static bool IsAllowedCharacter(char character)
    {
        return character
            is >= 'A' and <= 'Z'
            or '-' or '_'
            or >= '0' and <= '9';
    }
    private static bool IsSeparator(char character)
    {
        return character is '-' or '_';
    }
}