namespace CleanCatalog.Domain;

/// <summary>A rule of the catalog was broken.</summary>
/// <param name="field">What has to be fixed.</param>
/// <param name="message">Text for the user.</param>
public sealed class DomainException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;

    public static void When(bool broken, string field, string message)
    {
        if (broken)
        {
            throw new DomainException(field, message);
        }
    }
}
