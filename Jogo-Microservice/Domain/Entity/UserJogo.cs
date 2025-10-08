using Domain.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class UserJogo : EntityBase
    {
        public string Email { get; set; }
        public string JogoId { get; set; }
        public Jogo Jogo { get; set; }
    }
}
