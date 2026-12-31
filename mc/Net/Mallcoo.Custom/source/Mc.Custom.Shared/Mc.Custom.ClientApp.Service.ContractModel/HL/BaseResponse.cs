using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class BaseResponse<T> : ResponseModel<T> where T : BaseResponseDate
    {

    }

    public class BaseResponseDate
    {
        public long ReturnCode { get; set; }
        public string ReturnMessage { get; set; }
        public string ReturnTime { get; set; }
    }
}
