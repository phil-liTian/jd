using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class CustomException : Exception
    {
        private int _errorCode { get; set; }
        public int ErrorCode
        {
            get
            {
                return this._errorCode;
            }
        }

        public CustomException(int errCode)
        {

        }

        public CustomException(int errCode, string errMsg)
        : base(errMsg)
        {
            this._errorCode = errCode;
        }
    }
}
