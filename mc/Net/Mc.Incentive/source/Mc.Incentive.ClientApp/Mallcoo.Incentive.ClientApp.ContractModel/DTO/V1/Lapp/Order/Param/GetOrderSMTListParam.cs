using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 用户参与此活动的消费记录传入
    /// </summary>
    public class GetOrderSMTListParam : LappBaseParam
    {
        /// <summary>
        /// 满赠参与记录主键ID
        /// </summary>
        public long ID { get; set; }

        public long UserID { get; set; }
    }
}
