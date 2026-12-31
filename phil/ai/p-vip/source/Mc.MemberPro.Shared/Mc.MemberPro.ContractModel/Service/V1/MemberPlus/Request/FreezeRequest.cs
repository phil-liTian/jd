using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 付费会员冻结 入参DTO
    /// </summary>
    public class FreezeRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 付费会员ID【与 UserID 二选一】
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 用户ID【与 MemberPlusID 二选一】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 付费会员操作（0：冻结，1：解冻）【必填】
        /// </summary>
        public int Freeze { get; set; }

        /// <summary>
        /// 操作人ID【必填】
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人姓名【必填】
        /// </summary>
        public string OperateName { get; set; }

        /// <summary>
        /// 操作备注【选填】
        /// </summary>
        public string Desc { get; set; }
    }
}
