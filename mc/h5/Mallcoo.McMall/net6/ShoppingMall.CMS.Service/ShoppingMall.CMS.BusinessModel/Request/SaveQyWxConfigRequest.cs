using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 专属客服 企业微信配置
    /// </summary>
    public class SaveQyWxConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 企业微信配置ID
        /// </summary>
        public long QyWxConfigID { get; set; }
    }
}
