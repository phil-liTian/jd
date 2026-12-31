namespace Mc.Promotion.MP.WebSite.Models
{
    /// <summary>
    /// 多场次 周期循环
    /// </summary>
    public class ActivityCycleSessionModel
    {
        /// <summary>
        /// 场次名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 周期【用于删除数据】
        /// </summary>
        public string ActivityCycleID { get; set; }
        /// <summary>
        /// 周集合
        /// </summary>
        public List<int> WeekList { get; set; }
        /// <summary>
        /// 周展示循环周期[1-2-3-4-5-6-7]
        /// </summary>
        public string WeekIdStr { get; set; }
        /// <summary>
        /// 循环场次ID
        /// </summary>
        public long SessionID { get; set; }
        /// <summary>
        /// 场次时间
        /// </summary>
        public string SessionTime { get; set; }
        /// <summary>
        /// 入场开始时间
        /// </summary>
        public string EnterTime { get; set; }
        /// <summary>
        /// 单场次名额
        /// </summary>
        public int SingleCount { get; set; }
        /// <summary>
        /// 单场次操作名额
        /// </summary>
        public int SingleOperateCount { get; set; } = 0;
        /// <summary>
        /// 场次总名额
        /// </summary>
        public int CycleTotalCount { get; set; }
        /// <summary>
        /// 总名额操作名额
        /// </summary>
        public int CycleOperateTotalCount { get; set; } = 0;
        /// <summary>
        /// 剩余总名额
        /// </summary>
        public int CycleRemainCount { get; set; }
        /// <summary>
        /// 使用后剩余
        /// </summary>
        public int UseRemaindCount { get; set; }
        /// <summary>
        /// 当前分配后未使用名额
        /// </summary>
        public int NotUseCount { get; set; }
        /// <summary>
        /// 是否已删除
        /// </summary>
        public bool IsDel { get; set; }

    }

    public class ActivityCycleSessionModelList
    {

        /// <summary>
        /// 周期场次名称
        /// </summary>
        public string CycleName { get; set; }
        /// <summary>
        /// 用于修改、删除使用
        /// </summary>
        public string CycleActID { get; set; }
        /// <summary>
        /// 周期展示名称
        /// </summary>
        public string WeekNameList { get; set; }
        /// <summary>
        /// 周集合
        /// </summary>
        public List<int> WeekList { get; set; }
        /// <summary>
        /// 周展示循环周期[1-2-3-4-5-6-7]
        /// </summary>
        public string WeekIdStr { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;
        /// <summary>
        /// 多场次 周期循环展示集合
        /// </summary>
        public List<ActivityCycleSessionModel> SessionList { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityCycleSessionModelList()
        {
            SessionList = new List<ActivityCycleSessionModel>();
        }
    }
}
