using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 支付平台支付账号查询请求参数
    /// </summary>
    public class PayPlatformShopPayAccountQueryRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 店铺Id
        /// </summary>
        public List<long> ShopIds { get; set; }
        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopIds.Count <= 0)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopIds[0].ToString();
        }
    }
}
