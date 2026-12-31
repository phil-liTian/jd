namespace Mallcoo.LiteApp.MP.Website.Models.Params.Code
{
    public class UniversalCodeModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 路由地址
        /// </summary>
        public string RouteUrl { get; set; }
        /// <summary>
        /// 小程序wxAPPID
        /// </summary>
        public string WxMiniAppId { get; set; }
        /// <summary>
        /// 支付宝AppID
        /// </summary>
        public string AliMiniAppId { get; set; }
        /// <summary>
        /// 路由规则ID
        /// </summary>
        public string AliRouteGroup { get; set; }
    }
}
