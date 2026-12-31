using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 快递100订阅任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ExpressSubscribeTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 物流信息ID
        /// </summary>
        public long ExpressID { get; set; }

        /// <summary>
        /// 手机号 (顺丰快递必填)
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }


        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 执行内容
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ExpressSubscribeTask()
        {
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="expressID"></param>
        /// <param name="mobile"></param>
        public ExpressSubscribeTask(long mallID, long expressID, string mobile)
        {
            MallID = mallID;
            ExpressID = expressID;
            Mobile = mobile;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }
    }
}
