using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.CustomTask
{
    /// <summary>
    /// 定制主题与模板使用次数统计任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomTitleUsedStatsTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 目标id 暂时为 Order.ID
        /// </summary>
        public long TargetID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CustomTitleUsedStatsTask()
        {
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="targetID"></param>
        public CustomTitleUsedStatsTask(long mallID, long targetID)
        {
            MallID = mallID;
            TargetID = targetID;
            CreateTime = DateTime.Now;
            //延迟3秒,防止0元支付，由于主从同步问题导致查询不到订单信息
            ExecuteTime = DateTime.Now.AddSeconds(3);
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }
    }
}
