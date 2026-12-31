using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 付费会员生效 接口入参DTO
    /// </summary>
    public class MemberPlusTakeEffectRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 付费会员ID
        /// </summary>
        public long MemberPlusID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 付费会员变更事件类型
        /// </summary>
        public MemberPlusOperateType OperateType { get; set; }
    }
}
