using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Util
{
    public class BaseCustomException: Exception
    {
        public BaseCustomException(string message, int code=0) : base(message)
        {
            this.Code = code;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        public int Code { get; protected set; }
    }

    public class UserAuthException_Ext : BaseCustomException
    {
        public UserAuthException_Ext(int code,string messgae= "未找到用户信息") :base(messgae)
        {
            Code = code;
        }
    }
    public class MenberAuthException_Ext : BaseCustomException
    {
        public MenberAuthException_Ext(int code, string messgae = "未找到会员信息") : base(messgae)
        {
            Code = code;
        }
    }
}
