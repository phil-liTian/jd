using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.HostCore.Exceptions
{
    public class UserTokenErrorException : Exception
    {

        public UserTokenErrorException()
            : base()
        {

        }

        public UserTokenErrorException(string message)
            : base(message)
        {
 
        }
    }
}
