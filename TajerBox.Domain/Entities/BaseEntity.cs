namespace TajerBox.Domain.Entities;

/// <summary>
/// Base type for every entity in the domain. It carries the identity every table has and nothing
/// else; each entity declares its own columns, keeps its own state and exposes it through methods.
/// </summary>
public abstract class BaseEntity
{
    protected BaseEntity()
    {
    }

    public int Id { get; private set; }
}
