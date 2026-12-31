using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 领取单份赠品的传入实体
    /// </summary>
    public class GetSendOneFailParam : LappBaseParam
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 要领取的赠品ID
        /// </summary>
        public string SendID { get; set; }

        /// <summary>
        /// 发放赠品类型（1：积分，2：卡券，3：抽奖）
        /// </summary>
        public int SendType { get; set; }

        /// <summary>
        /// 抽奖ID（SendType=3时必填）
        /// </summary>
        public long BIID { get; set; }

        /// <summary>
        /// 卡券投放ID（SendType=2时必填）
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
    }
}
