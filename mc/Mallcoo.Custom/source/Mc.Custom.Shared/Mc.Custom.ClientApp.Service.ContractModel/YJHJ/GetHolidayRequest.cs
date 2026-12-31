using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    /// <summary>
    /// 节假日
    /// </summary>
    public class GetHolidayRequest : RequestModel
    {
        //
        // 摘要:
        //     日期
        public DateTime dateTime { get; set; }
    
   
    }
}
