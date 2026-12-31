using Mc.Custom.Enum.ITC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取建行银行卡会员
    /// </summary>
    public class BankMemberRequest: BaseMallIdUIDRequest
    {
        /// <summary>
        /// 小程序的openid
        /// </summary>
        public string MiniOpenID { get; set; }

        /// <summary>
        /// 验证状态   
        /// 0——代表用户有MUSE新天地卡并且手机号跟预留的手机号一致；
        /// 1——代表用户有MUSE新天地卡但手机号跟预留的手机号不一致；
        /// 2——代表用户没有绑卡或者用户没有MUSE新天地卡
        /// </summary>
        public string VerifyStatus { get; set; }
        /// <summary>
        /// 来源
        /// ITDXCX：表示来源建行银行小程序
        /// </summary>
        public string Source { get; set; }
    }
    /// <summary>
    /// 更新会员资料
    /// </summary>
    public class UpdateBankMemberRequest : BaseMallIdUIDRequest
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 生日
        /// </summary>

        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }
        /// <summary>
        /// 建行卡号
        /// </summary>
        public string Remark4 { get; set; }

    }
}
