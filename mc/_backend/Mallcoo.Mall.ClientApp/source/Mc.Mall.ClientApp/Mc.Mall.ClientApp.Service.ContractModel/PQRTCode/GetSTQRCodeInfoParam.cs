using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询入参
    /// </summary>
    public class GetSTQRCodeInfoParam: Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 跳转地址
        /// </summary>
        public JumpType JumpType { get; set; }
    }

    public class GetPQRTCodeCouponInfoParam: Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 小票二维码详情ID
        /// </summary>
        public string ID { get; set; }
    }
}
