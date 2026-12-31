namespace Mc.Tuan.MP.WebSite.Models.Params.TuanAI
{
    /// <summary>
    /// 查询团购列表
    /// </summary>
    public class GetTuanListByAIRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购生效开始时间
        /// </summary>
        public string BeginTime{get;set;}
        /// <summary>
        /// 团购生效结束时间
        /// </summary>
        public string EndTime{get;set;}
        /// <summary>
        /// 展示开始时间
        /// </summary>
        public string ShowBeginTime{get;set;}
        /// <summary>
        /// 展示结束时间
        /// </summary>
        public string ShowEndTime{get;set;}
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword{get;set;}
        /// <summary>
        /// 团购编号
        /// </summary>
        public string Id{get;set;}
        /// <summary>
        /// 归属分类
        /// </summary>
        public string Category{get;set;}
        /// <summary>
        /// 团购类型
        /// </summary>
        public string Type{get;set;}
        /// <summary>
        /// 是否支持分账
        /// </summary>
        public string EnableShareProfit { get; set; }
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 每页数据
        /// </summary>
        public int PageSize { get; set; } = 5;
    }

    /// <summary>
    /// 获取团购详情入参
    /// </summary>
    public class GetTuanDetialByAI
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购ID
        /// </summary>
        public long Id { get; set; }
    }

}
