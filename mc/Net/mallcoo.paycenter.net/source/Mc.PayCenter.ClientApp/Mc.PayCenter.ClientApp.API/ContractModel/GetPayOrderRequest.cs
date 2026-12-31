using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    /// <summary>
    /// 支付单请求
    /// </summary>
    public class GetPayOrderRequest : RequestModel
    {
        /// <summary>
        /// 商场编号
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 用户票据
        /// </summary>
        public string _token { get; set; }
        /// <summary>
        /// 平台
        /// </summary>
        public DataSource datasource { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// App可用支付宝开放平台支付
        /// </summary>
        public bool SupportAliOpenPay { get; set; }
    }
}
