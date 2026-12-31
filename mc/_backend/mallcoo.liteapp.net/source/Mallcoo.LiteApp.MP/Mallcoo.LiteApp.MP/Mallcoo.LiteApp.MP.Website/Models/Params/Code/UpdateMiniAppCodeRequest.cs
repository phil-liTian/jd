namespace Mallcoo.LiteApp.MP.Website.Models.Params.Code
{
    public class UpdateMiniAppCodeRequest:MallIDRequest
    {
        /// <summary>
        /// Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 微信appId
        /// </summary>
        public string WxMiniAppId { get; set; }
        /// <summary>
        /// 支付宝AppId
        /// </summary>
        public string AliMiniAppId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }
}
