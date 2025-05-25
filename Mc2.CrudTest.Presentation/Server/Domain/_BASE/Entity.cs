using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mc2.CrudTest.Presentation.Server.Domain._BASE;

public abstract class Entity
{
    protected Entity() { }

    int _Id;
    [Key]
    [Column(name: "id", Order = 0)]
    public virtual int Id
    {
        get => _Id;
        protected set => _Id = value;
    }
    [Column("created_at")]
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    [Column("updated_at")]
    public DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;
}