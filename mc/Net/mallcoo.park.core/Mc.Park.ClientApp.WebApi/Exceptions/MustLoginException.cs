using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ClientApp.WebApi.Exceptions
{
    // 弃用，使用用户中心的
    public class UserTokenErrorExceptionPark : Exception
    {

        public UserTokenErrorExceptionPark()
            : base()
        {

        }

        public UserTokenErrorExceptionPark(string message)
            : base(message)
        {
 
        }
    }
}
