using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 获取微信小程序太阳码接口入参
    /// </summary>
    public class GetWxShortCodeRequest
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品选择属性值Id
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 大屏渠道码
        /// </summary>
        public string ChannelCode { get; set; }
    }
}
