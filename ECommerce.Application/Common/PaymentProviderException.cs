using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Common
{
    public class PaymentProviderException : Exception
    {
        public PaymentProviderException(string message, Exception? innerException = null)
            : base(message, innerException) { }
    }
}
