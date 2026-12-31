using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.ActivitySignMQ.Client
{
    /// <summary>
    /// 审核通知数据实体
    /// </summary>
    public class ActSignAuditingNotifyItem
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActName { get; set; }
        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string ActStartTime { get; set; }
        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string ActEndTime { get; set; }
        /// <summary>
        /// 报名用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 一级分类ID
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 二级分类ID
        /// </summary>
        public long SubCategoryID { get; set; }
        /// <summary>
        /// 订单ID【未拆分前】
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 审核结束时间
        /// </summary>
        public string AuditingEndTime { get; set; }

    }
}
