using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Exceptions
{
    public class ElasticSearchException : Exception
    {
        public ElasticSearchException()
        {
            
        }

        public ElasticSearchException(string message) : base(message)
        {
            
        }
    }
}
