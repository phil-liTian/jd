using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1
{
    /// <summary>
    /// 批次流水下载信息
    /// </summary>
    public class StockFlowResponse : BaseResponse
    {
        /// <summary>
        /// 哈希算法类型，目前只支持SHA1。
        /// </summary>
        public string hash_type { get; set; }
        /// <summary>
        /// 安全校验码
        /// </summary>
        public string hash_value { get; set; }
        /// <summary>
        /// 下载链接
        /// </summary>
        public string url { get; set; }
    }
}
