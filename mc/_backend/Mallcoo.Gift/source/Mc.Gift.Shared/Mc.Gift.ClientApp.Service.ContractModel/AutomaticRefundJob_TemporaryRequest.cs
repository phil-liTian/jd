using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 刷数据
    /// </summary>
    public  class AutomaticRefundJob_TemporaryRequest:BaseMallIDRequest
    {
       /// <summary>
       /// 结束时间
       /// </summary>
        public DateTime endTime;
    }
}
