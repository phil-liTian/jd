using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 领券参数
    /// </summary>
    public class GetCouponParam : RequestModel
    {
        /// <summary>
        /// 发券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 平台类型 1：APP 2：轻应用 3：微信 4：苹果 5：安卓
        /// </summary>
        public int OPType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发券渠道 1：猫管家 2：小票二维码
        /// </summary>
        public int Type { get; set; }
    }
}
