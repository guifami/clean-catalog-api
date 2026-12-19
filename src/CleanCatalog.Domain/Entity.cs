namespace CleanCatalog.Domain;

public abstract class Entity
{
    /// <summary>Zero until the database creates it.</summary>
    public int Id { get; private set; }
}
