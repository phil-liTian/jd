using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Request
{
    /// <summary>
    /// 福禄请求参数
    /// </summary>
    public class FuluBaseRequest<T>
    {
        /// <summary>
        /// 分配给商户的appId
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 13位毫秒时间戳
        /// </summary>
        public long timestamp { get; set; }

        /// <summary>
        /// 	业务数据对象
        /// </summary>
        public T bizContent { get; set; }
    }
}
