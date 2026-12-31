using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取可以显示在前台的卡券模板集合【C端接口】 入参
    /// </summary>
    public class GetCouponRuleList_LappParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【选填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券投放ID集合【必填】
        /// </summary>
        public List<long> PICMIDList { get; set; }
    }
}
