using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 场次数据
    /// </summary>
    public class GetSessionsModel
    {
        public long ID { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动id
        /// </summary>
        public long ActivityID { get; set; }
        /// <summary>
        /// 场次日期（开始）
        /// </summary>
        public DateTime SessionStartDate { get; set; }
        /// <summary>
        /// 场次日期（结束）
        /// </summary>
        public DateTime SessionEndDate { get; set; }
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public DateTime SessionStartTime { get; set; }
        /// <summary>
        /// 场次结束时间
        /// </summary>
        public DateTime SessionEndTime { get; set; }
        /// <summary>
        /// 入场开始时间
        /// </summary>
        public DateTime EnterStartTime { get; set; }
        /// <summary>
        /// 入场结束时间
        /// </summary>
        public DateTime EnterEndTime { get; set; }
        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        public int RemainCount { get; set; }
        /// <summary>
        /// 是否是多场次
        /// </summary>
        public bool IsMultiSession;

        /// <summary>
        /// 场次类型 1|单场次 2|多场次 3|周期场次
        /// </summary>
        public PromotionSessionType SessionType;
    }
}
