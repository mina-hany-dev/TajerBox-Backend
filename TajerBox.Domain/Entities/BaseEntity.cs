namespace TajerBox.Domain.Entities;

/// <summary>
/// Base type for every entity in the domain. It carries the identity every table has and nothing
/// else; each entity declares its own columns.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}
