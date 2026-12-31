using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM2
{
    public class MQ_Sub_GradeRetain
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// crmUserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 当前卡等级ID
        /// </summary>
        public long CurCardID { get; set; }

        /// <summary>
        /// 当前卡等级名称
        /// </summary>
        public string CurCardTitle { get; set; }

        /// <summary>
        /// 目标卡等级ID
        /// </summary>
        public long TargetCardID { get; set; }

        /// <summary>
        /// 目标卡等级名称
        /// </summary>
        public string TargetCardTitle { get; set; }

        /// <summary>
        /// 保级时间
        /// </summary>
        public DateTime ExecutionTime { get; set; }
        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool IsMessageSwitch { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
}
