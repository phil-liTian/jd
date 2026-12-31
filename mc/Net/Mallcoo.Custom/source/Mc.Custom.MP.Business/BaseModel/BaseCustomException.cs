using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.BaseModel
{
    public class BaseCustomException : Exception
    {
        public BaseCustomException(string message, int code = 0) : base(message)
        {
            this.Code = code;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; protected set; }
    }
}
