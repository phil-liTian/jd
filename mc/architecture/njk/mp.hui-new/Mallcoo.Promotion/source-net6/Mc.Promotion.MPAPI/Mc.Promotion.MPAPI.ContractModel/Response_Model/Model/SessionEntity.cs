using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 场次信息
    /// </summary>
    public class SessionEntity
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 场次日期（开始）
        /// </summary>
        public string SessionStartDate { get; set; }
        /// <summary>
        /// 场次日期（结束）
        /// </summary>
        public string SessionEndDate { get; set; }
        /// <summary>
        /// 场次开始时间
        /// </summary>
        public string SessionStartTime { get; set; }
        /// <summary>
        /// 场次结束时间
        /// </summary>
        public string SessionEndTime { get; set; }
        /// <summary>
        /// 入场开始时间
        /// </summary>
        public string EnterStartTime { get; set; }
        /// <summary>
        /// 入场结束时间
        /// </summary>
        public string EnterEndTime { get; set; }
        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        public int OverCount { get; set; }
    }
}
