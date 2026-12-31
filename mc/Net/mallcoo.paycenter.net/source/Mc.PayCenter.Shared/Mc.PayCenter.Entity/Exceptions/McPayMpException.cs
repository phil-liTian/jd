using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    public class McPayMpException : Exception
    {
        public McPayMpException()
        {

        }
        public McPayMpException(ResponseCode response)
         : base(response.Description())
        {

        }
        public McPayMpException(string message)
        : base(message)
        {

        }
        public McPayMpException(ResponseCode response, Exception inner)
        : base(response.Description(), inner)
        {

        }
    }
}
