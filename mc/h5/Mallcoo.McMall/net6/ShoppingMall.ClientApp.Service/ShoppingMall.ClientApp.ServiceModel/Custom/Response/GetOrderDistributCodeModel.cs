using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取订单的DistributCode
    /// </summary>
    public class GetOrderDistributCodeModel
    {
        /// <summary>
        /// 是否是自用提货
        /// </summary>
        public bool SelfBuy { get; set; }

        /// <summary>
        /// 分销码
        /// </summary>
        public string DistributCode { get; set; }

        /// <summary>
        /// 用户类型: 1-普通注册用户 | 2-分销员用户 | 3-经销商用户 | 4-厂商用户 | 5-平台用户
        /// </summary>

        public int Type { get; set; }

        public GetOrderDistributCodeModel()
        {
            DistributCode = "";
        }
    }
}
