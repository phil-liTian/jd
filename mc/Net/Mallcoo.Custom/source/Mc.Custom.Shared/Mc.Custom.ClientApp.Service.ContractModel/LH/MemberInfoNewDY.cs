using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.LH
{
    /// <summary>
    /// 查询用户返回结果
    /// </summary>
    public class MemberInfoNewDY
    {
        /// <summary>
        /// 会员Id
        /// </summary>
        public string MemberID { get; set; }
        /// <summary>
        /// 实体卡号
        /// </summary>
        public string MembCardId { get; set; }
        /// <summary>
        /// 电银会员ID
        /// </summary>
        public string DYmemberNo { get; set; }
    }
}
