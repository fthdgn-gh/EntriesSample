namespace EntriesSample.Entities;

public class User : Entity
{
    public virtual string Handle { get; set; }
    public virtual string Hash { get; set; }
    public virtual string Salt { get; set; }
}