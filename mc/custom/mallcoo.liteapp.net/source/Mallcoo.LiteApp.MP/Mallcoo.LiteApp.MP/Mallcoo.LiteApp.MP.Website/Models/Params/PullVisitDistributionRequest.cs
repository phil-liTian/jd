namespace Mallcoo.LiteApp.MP.Website.Models.Params
{
    public class PullVisitDistributionRequest
    {
        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime BeginDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndDate { get; set; }
    }
}
