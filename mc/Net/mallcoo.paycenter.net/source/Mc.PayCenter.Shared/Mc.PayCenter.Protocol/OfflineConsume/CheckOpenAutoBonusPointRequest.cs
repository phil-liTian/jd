using Raven.Rpc.IContractModel;

namespace Mc.PayCenter.Protocol.OfflineConsume
{
    /// <summary>
    /// 
    /// </summary>
    public class CheckOpenAutoBonusPointRequest : RequestModel, ISearchKey, IRequestValidate
    {

        /// <summary>
        /// 所属平台类型 1|支付宝,2|微信,3|云闪付
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 平台产品类型  1|支付宝（口碑）,2|支付宝（直联）3:支付宝（间联）,4|微信商圈,5|云闪付商圈
        /// </summary>
        public int ProductType { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 请求Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }


        /// <summary>
        /// 校验参数
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (PlatformType <= 0 || ShopId <= 0)
            {
                return false;
            }
            return true;
        }

    }
}
