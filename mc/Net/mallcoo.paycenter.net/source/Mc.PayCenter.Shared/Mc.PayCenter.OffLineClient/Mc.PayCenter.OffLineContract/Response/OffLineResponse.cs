using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.OffLineContract.Response
{
    public class OffLineResponse:ResponseModel<int>
    {
        public OffLineResponse(int code,string msg)
        {
            Code = code;
            Message = msg;
        }

        public OffLineResponse() : this(1, "ok")
        {
        }
    }
}
