using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request
{
    /// <summary>
    /// 会员充值
    /// </summary>
    public class MemberRechargeRequest
    {
        /// <summary>
        /// 外部充值订单号
        /// </summary>
        public string orderId { get; set; }

        /// <summary>
        /// 充值列表
        /// </summary>
        public List<RechargeInfo> rechargeList { get; set; }

        public MemberRechargeRequest()
        {
            rechargeList=new List<RechargeInfo>();
        }
    }

    public class RechargeInfo {

        /// <summary>
        /// 会员账号类型
        /// 1- 手机号
        /// 2- 会员卡号
        /// 3- Openid
        /// 4- 会员动态码
        /// 6 会员编号
        /// </summary>
        public string idType { get; set; } = "1";

        /// <summary>
        /// 会员账号
        /// </summary>
        public string memberId { get; set; }

        /// <summary>
        /// 充值类型
        /// 1- 余额充值
        /// 2- 积分
        /// </summary>
        public string reChargeType { get; set; } = "1";

        /// <summary>
        /// 充值数量
        /// 余额充值：单位元
        /// 积分充值：积分数
        /// </summary>
        public string amount { get; set; }

    }
}
