using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.ServerHost
{
    [DataContract]
    public class ResponseExtend:ResponseModel<int>
    {
        [DataMember(Name = "Code")]
        public int Code { get; set; }
        [DataMember(Name = "Message")]
        public string Message { get; set; }
        [DataMember(Name = "m")]
        public int M { get; set; }
        [DataMember(Name = "e")]
        public string E { get; set; }

        public ResponseExtend(int code, string msg)
        {
            Code = M = code;
            Message = E = msg;
        }

        public override string GetCode()
        {
            return Code.ToString();
        }
    }
}
