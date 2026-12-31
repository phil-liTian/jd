using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Park.Model
{
    /// <summary>
    /// 会员信息
    /// </summary>
    public class MemberInfo
    {
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public string MemberGrade { get; set; }
    }

    /// <summary>
    /// 会员信息
    /// </summary>
    public class MemberCardNo
    {
        /// <summary>
        /// 会员卡等级
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }
    }
}
