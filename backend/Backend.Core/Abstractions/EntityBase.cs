namespace Backend.Core.Abstractions;

public abstract class EntityBase<TId>
    where TId : struct
{
    public TId Id { get; set; }
}
