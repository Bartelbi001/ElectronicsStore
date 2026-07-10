public abstract class Entity<TId> 
    where TId : notnull
{
    public TId Id { get; }
    
    protected Entity(TId id)
    {
        Id = id;
    }
}