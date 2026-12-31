using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 一键补领的传入实体
    /// </summary>
    public class GetSendAllFailParam : LappBaseParam
    {
        /// <summary>
        /// 满赠参与记录（订单）ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
    }
}
