using Domain.Entity;
using Domain.Repository;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class PaymentEventRepository : EFRepository<PaymentEvent>, IPaymentEventRepository
    {
        public PaymentEventRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<PaymentEvent>> GetAllEventsByPaymentId(string paymentId)
        {
            return await _context.PaymentEvents.Where(e => e.PaymentId == paymentId)
                                  .OrderBy(e => e.CreateDate)
                                  .ToListAsync();
        }

        public async Task<PaymentEvent> GetLastEventByPaymentId(string paymentId)
        {
            return await _context.PaymentEvents.Where(e => e.PaymentId == paymentId)
                                  .OrderBy(e => e.CreateDate)
                                  .LastAsync();
        }
    }
}
