using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Request
{
    /// <summary>
    /// 配置面单打印员
    /// </summary>
    public class UpdatePrinterRequest
    {
        /// <summary>
        /// 打印员 openid
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 更新类型。bind表示绑定；unbind表示解除绑定。
        /// </summary>
        public string update_type { get; set; }

        /// <summary>
        /// 用于平台型小程序设置入驻方的打印员面单打印权限，同一打印员最多支持10个tagid，使用半角逗号分隔，中间不加空格，如填写123,456
        /// 暂定为商户id
        /// </summary>
        public string tagid_list { get; set; }
    }
}
