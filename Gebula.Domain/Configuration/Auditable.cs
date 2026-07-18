namespace Gebula.Domain.Configuration;

public abstract class Auditable
{
    public Guid Id { get; set; }= Guid.NewGuid();
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
