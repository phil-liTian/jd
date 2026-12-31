using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel
{
    /// <summary>
    /// 微信回调发券接口入参
    /// </summary>
    public class WXCallbackToSendCouponParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 微信带参二维码唯一ID【必传】
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 扫码用户ID【必传】
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
    }
}
