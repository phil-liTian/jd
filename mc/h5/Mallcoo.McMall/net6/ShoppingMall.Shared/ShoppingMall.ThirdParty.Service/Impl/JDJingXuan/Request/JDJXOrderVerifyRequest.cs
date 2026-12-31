using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{
    /// <summary>
    /// PLUS权益对外校验
    /// </summary>
    public class JDJXOrderVerifyRequest: JDJXBaseRequest
    {
        /// <summary>
        /// 渠道编号，产品提供
        /// </summary>
        public string channelNo { get; set; }

        /// <summary>
        /// 对应权益包编号，在下单时渠道ID与权品包ID必须相匹配，否则报错，必填。
        /// </summary>
        public string packageNo { get; set; }

        /// <summary>
        /// 权益项编号
        /// </summary>
        public string itemNo { get; set; }

        /// <summary>
        /// jdPin，jdPin与手机号必填其一，jdPin第一优先判断
        /// </summary>
        public string jdPin { get; set; }

        /// <summary>
        /// 京东PIN与手机号必传其一。
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 该客户的身份证信息，非必填。需要加密
        /// </summary>
        public string certNo { get; set; }

        /// <summary>
        /// 该客户的姓名信息，非必填。需要加密
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 第三方客户ID不可为空
        /// </summary>
        public string customerNo { get; set; }
    }
}
