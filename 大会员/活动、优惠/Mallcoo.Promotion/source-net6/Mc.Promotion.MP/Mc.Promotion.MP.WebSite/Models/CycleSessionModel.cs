namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 多场次循环周期
    /// </summary>
    public class CycleSessionModel
    {
        /// <summary>
        /// 周期场次名称
        /// </summary>
        public string CycleName { get; set; }
        /// <summary>
        /// 周期展示名称
        /// </summary>
        public string WeekNameList { get; set; }
        /// <summary>
        /// 场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 循环周期
        /// </summary>
        public List<int> WeekIdList { get; set; }
        /// <summary>
        /// 循环周期[1-2-3-4-5-6-7]
        /// </summary>
        public string WeekIdStr { get; set; }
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
        /// 单场次名额
        /// </summary>
        public int SingleCount { get; set; }
        /// <summary>
        /// 操作名额【正数+，负数减】
        /// </summary>
        public int OperateSingleCount { get; set; }
        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余总名额
        /// </summary>
        public int TotalRemaindCount { get; set; }
        /// <summary>
        /// 操作名额【正数+，负数减】
        /// </summary>
        public int OperateTotalCount { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDelete { get; set; }
    }
}
