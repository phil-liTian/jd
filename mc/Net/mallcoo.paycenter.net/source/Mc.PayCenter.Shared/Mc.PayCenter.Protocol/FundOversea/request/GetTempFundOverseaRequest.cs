using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{
   /// <summary>
   /// 获取临时出境单请求参数
   /// </summary>
    public class GetTempFundOverseaRequest : RequestModel, ISearchKey
    {

        /// <summary>
        /// 临时出境单ID
        /// </summary>
        public string TempFundOverseaOrderId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 用户UserId
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return TempFundOverseaOrderId;
        }
    }
}
