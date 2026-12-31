using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 商圈积分授权查询请求参数
    /// </summary>
    public class QueryUserAuthRequest
    {
        /// <summary>
        ///顾客openid
        /// </summary>
        public string openid { get; set; }
        /// <summary>
        /// 小程序appid
        /// </summary>
        public long appid { get; set; }

        /// <summary>
        ///商圈商户ID
        /// </summary>
        public string sub_mchid { get; set; }
    }
}
