using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询投放渠道数据
    /// </summary>
    public class QueryPutInChannelParam : BaseParam
    {
        /// <summary>
        /// 渠道值
        /// </summary>
        public int ChannelEnumValue { get; set; }
    }
}
