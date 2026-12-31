using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 绑定停车券
    /// </summary>
    public class BindParkCouponRequest: RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }

        /// <summary>
        /// 消费:1 会员权益卡级别：2 生日：3
        /// </summary>
        public int Channel { get; set; } = 1;
    }
}
