using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request
{
    /// <summary>
    /// 会员账户查询
    /// </summary>
    public class MemberQueryRequest
    {
        /// <summary>
        /// 会员账号类型
        /// 1- 手机号 
        /// 2- 会员卡号
        /// 3- Openid 
        /// 4- 会员动态码
        /// 5- 外部会员 ID 
        /// 6- 内部会员 ID
        /// </summary>
        public string idType { get; set; } = "1";

        /// <summary>
        /// 会员账号
        /// </summary>
        public string memberId { get; set; }


        /// <summary>
        /// 调用的接口版本
        /// </summary>
        public string version { get; set; } = "1.0";
    }
}
