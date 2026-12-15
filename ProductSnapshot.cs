// ProductSnapshot holds
// Url, Name, Price, Currency, InStock, CheckedAt

public record ProductSnapshot(
    string Url,
    string Name,
    decimal Price,
    string Currency,
    bool InStock,
    DateTime CheckedAt);
