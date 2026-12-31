using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 支付请求
    /// </summary>
    public class PayRequest : UserRequestBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 成功回调地址
        /// </summary>
        public string SuccessCallbackUrl { get; set; }
        /// <summary>
        /// 失败回调地址
        /// </summary>
        public string FailCallbackUrl { get; set; }
        /// <summary>
        /// 微信用户openid
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 数据源
        /// </summary>
        public DataSource datasource { get; set; }

        public string _token { get; set; }
    }
}
