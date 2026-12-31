using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.Apply.WxBusinessCircleApply
{
    /// <summary>
    /// 商圈进件删除分账接收方请求
    /// </summary>
    public class CircleApplyDeleteReceiversData
    {
        /// <summary>
        /// 公众账号ID
        /// </summary>
        public string appid { get; set; }

        /// <summary>
        /// 接收方类型,MERCHANT_ID：商户.默认   PERSONAL_OPENID：个人
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 接收方账号类型是MERCHANT_ID时，是商户号。类型是PERSONAL_OPENID时，是个人openid
        /// </summary>
        public string account { get; set; }
    }
}
