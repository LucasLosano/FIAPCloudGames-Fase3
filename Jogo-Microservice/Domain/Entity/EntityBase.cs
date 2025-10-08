namespace Domain.Entity
{
    public class EntityBase
    {
        public string Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    }
}
