using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 
    /// </summary>
    public class MerchantFundBalanceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付渠道，如果查询0，是查询所有的支付渠道信息
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
