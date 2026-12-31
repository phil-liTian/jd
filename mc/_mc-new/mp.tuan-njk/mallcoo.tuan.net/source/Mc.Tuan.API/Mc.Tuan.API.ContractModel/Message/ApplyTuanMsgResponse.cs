using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Message
{
    /// <summary>
    /// 预约消息提醒
    /// </summary>
    public class ApplyTuanMsgResponse: ResponseModel<bool>
    {
        public ApplyTuanMsgResponse(string msg,bool data):this(1,msg,data)
        {

        }

        public ApplyTuanMsgResponse(int code, string msg,bool data)
        {
            Code = code;
            Message = msg;
            Data = data;
        }
    }
}
