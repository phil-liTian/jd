using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.FundOversea
{

    /// <summary>
    /// 批次申请出境单
    /// </summary>
    public class FundOverseaOrderBatchRequest : RequestModel, ISearchKey, IRequestValidate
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
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 支付账号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 支付渠道,固定填写33
        /// </summary>
        public int PayChannel { get; set; }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return TempFundOverseaOrderId;
        }




        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (MallId <= 0 || string.IsNullOrEmpty(TempFundOverseaOrderId) || (ShopId<=0 && MchId<=0))
            {
                return false;
            }
            return true;
        }

    }
}
