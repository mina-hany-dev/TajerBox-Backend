namespace TajerBox.Domain.Entities;

public abstract class BaseEntity
{
    protected BaseEntity()
    {
        PublicId = Guid.NewGuid();
    }

    public int Id { get; private set; }

    public Guid PublicId { get; private set; }
}
