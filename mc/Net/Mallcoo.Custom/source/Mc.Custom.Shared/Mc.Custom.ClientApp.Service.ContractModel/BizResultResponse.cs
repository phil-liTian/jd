using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class BizResultResponse
    {
        public int bizCode { get; set; }
        public string msg { get; set; }
    }
    public class BizResultResponse<TData> : BizResultResponse
    {
        public TData data { get; set; }

    }
}
