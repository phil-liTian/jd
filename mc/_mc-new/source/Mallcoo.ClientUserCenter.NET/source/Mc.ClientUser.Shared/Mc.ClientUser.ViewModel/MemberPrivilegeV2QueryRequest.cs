using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class MemberPrivilegeV2QueryRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 权益名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 权益类型
        /// </summary>
        public PrivilegeType? PrivilegeType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }

        /// <summary>
        /// 展示期限开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 展示期限结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
