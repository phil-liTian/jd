using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request
{
    public class CQBaseRequest
    {
        /// <summary>
        /// 时间戳，以毫秒为单位。校验开发者与橙券的时间差，橙券允许开发者请求最大时间误差为3分钟 (3*60*1000)
        /// </summary>
        public long timestamp { get; set; }

        /// <summary>
        /// 商户账号，由橙券提供，
        /// </summary>

        public string app_id { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }
    }
}
