using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 查询商户资金出境详情请求参数
    /// </summary>
    public class ShopFundOverseaDetailRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 支付渠道,固定传33：电商收付通
        /// </summary>
        public int PayChannel { get; set; }


        /// <summary>
        /// 验证基础字段的情况
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (ShopId <= 0 || MallId <= 0)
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
            return ShopId.ToString();
        }
    }
}
