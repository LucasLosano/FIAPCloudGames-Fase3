namespace Domain.Entity
{
    public class PaymentEvent : EntityBase
    {
        public string PaymentId { get; set; }
        public string EventType { get; set; } = default!;
        public string Data { get; set; } = default!;
    }
}
