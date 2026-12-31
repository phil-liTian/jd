using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Promotion.Service.ContractModel
{
    #region 需要提醒的集合
    /// <summary>
    /// 需要提醒的集合
    /// </summary>
    public class RemindModel
    {
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        public DateTime EnterStartTime { get; set; }
        /// <summary>
        ///次数
        /// </summary>
        public int Count { get; set; }
    }
    #endregion
}
