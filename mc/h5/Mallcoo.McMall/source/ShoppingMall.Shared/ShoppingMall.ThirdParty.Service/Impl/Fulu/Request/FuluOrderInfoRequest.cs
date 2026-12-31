using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 订单查询接口
    /// </summary>
    public class FuluOrderInfoRequest
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 外部订单编号
        /// </summary>
        public string outOrderNo { get; set; }
    }
}
