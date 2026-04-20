namespace FieldServiceScheduling.Domain.ValueObjects;

public sealed record Address(
    string Street,
    string City,
    string State,
    string PostalCode,
    string Country = "US")
{
    public override string ToString() =>
        $"{Street}, {City}, {State} {PostalCode}, {Country}";
}
