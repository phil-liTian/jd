using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 更新微信物流配置
    /// </summary>
    public class UpdWxExpressConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 微信物流助手类型 1 商场签约  2 商户签约
        /// </summary>
        public int WxExpressType { get; set; }

        /// <summary>
        /// 微信物流对应的物流公司编码
        /// </summary>
        public List<string> DeliveryIdList { get; set; }
    }
}
