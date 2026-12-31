using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Task.MemberPlus
{
    /// <summary>
    /// 付费会员状态变更通知 返回DTO
    /// </summary>
    public class PushStatusChangeModel
    {
        /// <summary>
        /// 请求ID【唯一标识、且按变更顺序排序】
        /// </summary>
        public string RequestID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 变更类型
        /// </summary>
        public MemberPlusOperateType ChangeType { get; set; }

        /// <summary>
        /// 变更前卡级ID
        /// </summary>
        public long BeforeCardLevelID { get; set; }

        /// <summary>
        /// 变更前卡级名称
        /// </summary>
        public string BeforeCardLevelName { get; set; }

        /// <summary>
        /// 变更后卡级ID
        /// </summary>
        public long AfterCardLevelID { get; set; }

        /// <summary>
        /// 变更后卡级名称
        /// </summary>
        public string AfterCardLevelName { get; set; }

        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 初次成为付费会员日期
        /// </summary>
        public DateTime FirstBuyTime { get; set; }

        /// <summary>
        /// 付费会员到期日期
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 操作备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 价格规格ID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 价格规格名称
        /// </summary>
        public string SkuName { get; set; }

    }
}
