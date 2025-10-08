using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class PaymentAuthorized
    {
        public string PaymentId { get; set; }
        public string JogoId { get; set; }
        public string AuthorizedBy { get; set; } = default!;
    }
}
