using Mc.CatCoupon.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel
{
    /// <summary>
    /// banner配置
    /// </summary>
    public class BannerConfigResponse
    {
        /// <summary>
        /// 如果是H5的形式
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 图片地址，注意要转换之后才能使用
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 跳转形式
        /// </summary>
        public MenuChannel RedirectType { get; set; }

        /// <summary>
        /// 小程序参数
        /// </summary>
        public BannerConfigMiniAppResponse MiniAppParams { get; set; }

        /// <summary>
        /// 小程序title，可能会用来做埋点
        /// </summary>
        public string Title { get; set; }
    }

    /// <summary>
    /// 小程序参数
    /// </summary>
    public class BannerConfigMiniAppResponse
    {
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 小程序跳转Path
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 扩展数据，一般是json格式
        /// </summary>
        public string ExtraData { get; set; }
    }
}
