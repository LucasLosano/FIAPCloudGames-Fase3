using Domain.Entity;

namespace Domain.Repository
{
    public interface IPaymentEventRepository : IRepository<PaymentEvent>
    {
        Task<List<PaymentEvent>> GetAllEventsByPaymentId(string id);
        Task<PaymentEvent> GetLastEventByPaymentId(string id);
    }
}
