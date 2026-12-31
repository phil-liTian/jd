using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{
    /// <summary>
    /// 创建临时出境单请求参数
    /// </summary>
    public class TempFundOverseaBatchRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 出境单列表
        /// </summary>
        public List<FundOverseaOrderData> FundOverseaOrderList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 支付中心商户账号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        public string GetSearchKey()
        {
            return UserId.ToString();
        }

        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId<=0 || FundOverseaOrderList == null || FundOverseaOrderList.Count < 1 || UserId == 0)
            {
                return false;
            }

            return true;
        }
    }



    /// <summary>
    /// 
    /// </summary>
    public class FundOverseaOrderData
    {
        /// <summary>
        /// 资金出境订单订单号
        /// </summary>
        public string FundOverseaOrderId { get; set; }
        /// <summary>
        /// 出境金额
        /// </summary>
        public long Amount { get; set; }
    }
}
