using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDaSquares
{
    /// <summary>
    /// 万达-支付宝/微信支付积分授权状态
    /// </summary>
    public class WanDaSquaresAuthorizationToPayPointsRequest : BaseMallIdUIDRequest, ISearchKey
    {
        /// <summary>
        /// SearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return "MallID" + Mallid + ",UID" + UID;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class WanDaSquaresAuthorizationToPayPointsResponse
    {
        /// <summary>
        /// 支付宝授权
        /// </summary>
        public bool AliAuth { get; set; }
        /// <summary>
        /// 微信授权
        /// </summary>
        public bool WeiXinAuth { get; set; }

    }
}
