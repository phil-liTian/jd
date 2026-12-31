using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Tuan.API.ContractModel.Refund
{
    /// <summary>
    /// 券过期通知参数
    /// </summary>
    public class CouponExpiredNotify:RequestModel
    {

        /// <summary>
        /// 券业务号(订单项ID)
        /// </summary>
        public string BussinessId { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 券过期时间
        /// </summary>
        public DateTime ExpiredTime { get; set; }
    }
}
