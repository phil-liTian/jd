using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 京东聚合支付-银行列表请求体
    /// </summary>
    public class JdAggregateBankListBody
    {
        /// <summary>
        /// 银行关键字
        /// </summary>
        public string KeyName { get; set; }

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
