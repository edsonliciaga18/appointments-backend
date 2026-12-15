namespace appointments_backend.Entities.Base
{
    public abstract class AuditableEntity
    {
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
    }
}
