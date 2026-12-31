using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 二级商业请求体
    /// </summary>
    public class JdAggregateSecondIndustryBody
    {
        /// <summary>
        /// 一级行业code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public int channel { get; set; }
    }
}
