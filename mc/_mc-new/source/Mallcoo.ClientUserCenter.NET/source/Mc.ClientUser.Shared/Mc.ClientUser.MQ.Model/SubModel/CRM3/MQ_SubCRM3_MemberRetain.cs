using Mc.ClientUser.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel.CRM3
{
    public class MQ_SubCRM3_MemberRetain
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long projectId { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }
        /// <summary>
        /// 当前卡等级ID
        /// </summary>
        public long curCardID { get; set; }
        /// <summary>
        ///当前卡等级名称
        /// </summary>
        public string curCardTitle { get; set; }
        /// <summary>
        /// 目标卡等级ID
        /// </summary>
        public long targetCardID { get; set; }
        /// <summary>
        ///目标卡等级名称
        /// </summary>
        public string targetCardTitle { get; set; }
        /// <summary>
        /// 保级时间
        /// </summary>
        public DateTime executionTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 是否发送消息
        /// </summary>
        public bool isMessageSwitch { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime? sendTime { get; set; }
    }
}
