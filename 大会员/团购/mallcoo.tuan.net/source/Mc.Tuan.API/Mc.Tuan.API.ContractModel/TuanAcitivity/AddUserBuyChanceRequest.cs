using Mc.Tuan.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    public class AddUserBuyChanceRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 营销活动ID
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }


        /// <summary>
        /// 业务订单号，用于判重，同一笔交易只能增加一次机会
        /// </summary>
        public string BusinessOrderId { get; set; }

        /// <summary>
        /// 业务类型，暂时只有IMS，JDFree
        /// </summary>
        public BuyChanceBusinessType BusinessType { get; set; }

        /// <summary>
        /// 本次增加机会
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 业务号，用于业务方区别触发条件(例如:IMS营销计划ID)
        /// </summary>
        public string BusinessCode { get; set; }

    }
}
