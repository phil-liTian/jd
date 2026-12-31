using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商户秒杀活动上线通知任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopSeckillMessageTask:IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        public long SeckillID { get; set; }

        /// <summary>
        /// 任务状态
        /// </summary>
        public Status Status { get; set; }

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
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public ShopSeckillMessageTask()
        {
            CreateTime=DateTime.Now;
            ExecuteTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="seckillID"></param>
        /// <param name="creatorID"></param>
        /// <param name="creator"></param>
        public ShopSeckillMessageTask(long mallID, long shopID, long seckillID, long creatorID, string creator):this()
        {
            MallID = mallID;
            ShopID = shopID;
            SeckillID = seckillID;
            CreatorID = creatorID;
            Creator = creator;
        }
    }
}
