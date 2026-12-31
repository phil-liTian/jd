using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 商品审核结果同步
    /// </summary>
    public class TiktokProductSyncRequest_bak: BaseRequest
    {
        /// <summary>
        /// 消息类型，用于区分各类消息，商品审核的event为life_product_audit
        /// </summary>
        public string @event { get; set; }

        /// <summary>
        /// 对应服务商平台或开发者平台中的APPID，应用ID
        /// </summary>
        public string client_key { get; set; }

        /// <summary>
        /// 消息内容，根据需要解析消息内容，不同类型的消息内容不同
        /// </summary>
        public string content { get; set; }

        /// <summary>
        /// 抖音内部日志id，可提供给抖音方便排查问题
        /// </summary>
        public string log_id { get; set; }
    }
}
