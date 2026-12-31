using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.General
{
    /// <summary>
    /// 验证码 入参基础DTO
    /// </summary>
    public class VCodeBaseRequest : BaseRequest
    {
        /// <summary>
        /// 类型 - 短信：1,图形：2,滑动：3
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// Mallcoo.Lib.Enum.MobileType枚举值
        /// </summary>
        public int MobileType { get; set; }

        public VCodeBaseRequest()
        {
            Type = 2;//图形验证码
            MobileType = 6; //实名认证
        }
    }
}
