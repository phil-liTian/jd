using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    /// <summary>
    /// 券同步重试
    /// </summary>
    public class CouponSyncErrorRecordRetryJobRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        public override string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
}
