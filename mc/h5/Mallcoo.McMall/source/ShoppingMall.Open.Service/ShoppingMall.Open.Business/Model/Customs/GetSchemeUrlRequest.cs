using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.Customs
{
    /// <summary>
    ///  百度获取小程序SchemeUrl 接口参数
    /// </summary>
    public class GetSchemeUrlRequest
    {
        /// <summary>
        /// 调用微信 API2 需要的 jump_wxa.path 【 没 有 加 入 验 签】
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 调用微信 API2 需要的 jump_wxa.query 【 没 有 加 入 验 签】
        /// </summary>
        public string Query { get; set; }

        /// <summary>
        /// 微信原始ID
        /// </summary>
        public string OriginId { get; set; }

        /// <summary>
        /// 请求当前时间戳（毫秒）
        /// </summary>
        public long CurrentTime { get; set; }
        
        /// <summary>
        /// 签名
        /// </summary>
        public string Sign { get; set; }
    }
}
