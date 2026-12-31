using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 商圈收付通添加分帐方请求体
    /// </summary>
    public class CircleApplyAddReceiversData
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
        /// <summary>
        /// 接收方名称，当type为MERCHANT_ID时，接收方名称是商户全称。
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 接收方名称的密文
        /// </summary>
        public string encrypted_name { get; set; }

        /// <summary>
        /// 与分账方的关系类型，默认PLATFORM：平台
        /// </summary>
        public string relation_type { get; set; }

    }
}
