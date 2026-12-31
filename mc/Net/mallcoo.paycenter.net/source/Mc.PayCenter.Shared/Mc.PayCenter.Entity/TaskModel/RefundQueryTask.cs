using MongoDB.Bson.Serialization.Attributes;

namespace Mc.PayCenter.Entity.TaskModel
{
    /// <summary>
    /// 退款查询任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RefundQueryTask:RefundTask
    {
        /// <summary>
        /// 退款请求错误次数
        /// </summary>
        public int ErrorCount { get; set; }
    }
}
