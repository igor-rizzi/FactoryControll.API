namespace FactoryControll.Domain.Common;

/// <summary>Base de todas as entidades persistidas. O Id é gerado pelo banco.</summary>
public abstract class Entity
{
    public long Id { get; protected set; }
}
