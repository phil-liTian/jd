using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request
{

    /// <summary>
    ///  权益包下单接口
    /// </summary>
    public class JDJXSubmitOrderRequest: JDJXBaseRequest
    {
        /// <summary>
        /// 权益池编号
        /// 由菁权益平台在该机构下的项目中配置的权益池，该项目ID只能调取该权益池下的权益包编号。
        /// </summary>
        public string poolId { get; set; }

        /// <summary>
        /// 权益包编号
        /// 对应权益包编号，在下单时渠道ID与权品包ID必须相匹配，否则报错，必填。
        /// </summary>
        public string packageNo { get; set; }

        /// <summary>
        /// 权益项编号
        /// 对应我司权益项中对应的供应商权益项编号.当前非必填,可传空。
        /// 传该字段时，必须是直冲包，包下只能有一个组，而且只能用一次,否则提交会拦截。可以有多个项。
        /// </summary>
        public string itemNo { get; set; }

        /// <summary>
        /// 权益包数量
        /// 订单的数量，必填。
        /// </summary>
        public int count { get; set; }

        /// <summary>
        /// 总支付金额
        /// 总支付金额. 数据校验用.两位小数单位元.销售价x数量
        /// </summary>
        public string sumPayAmount { get; set; }

        /// <summary>
        /// 第三方订单ID
        /// 渠道方的该订单唯一ID值，必填。
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 手机号
        /// 该客户手机号和京东pin，必填其一。
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 身份证号
        /// 该客户的身份证信息，非必填。
        /// </summary>
        public string certNo { get; set; }

        /// <summary>
        /// 姓名
        /// 该客户的姓名信息，非必填。
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 收货地址
        /// 实物-收货地址信息（全地址，含省市区县镇，详情地址）
        /// </summary>
        public string receiverFullAddress { get; set; }

        /// <summary>
        /// 收件人手机号
        /// 收件人手机号，限11位手机号
        /// </summary>
        public string receiverMobile { get; set; }

        /// <summary>
        /// 收件人姓名
        /// 收件人姓名。
        /// </summary>
        public string receiverName { get; set; }
    }
}
