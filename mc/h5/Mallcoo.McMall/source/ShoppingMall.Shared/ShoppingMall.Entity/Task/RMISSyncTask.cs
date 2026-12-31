using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// RMIS商品同步任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RMISSyncTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 执行信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 上一次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastSyncTime { get; set; }

        /// <summary>
        /// 最新手动同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ManualSyncTime { get; set; }

        /// <summary>
        /// 状态 - 获取到数据之后就删除
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 任务更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }


        public RMISSyncTask()
        {
            this.LastSyncTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            //新增的时候给一个默认的时间 便于添加索引
            this.ManualSyncTime = DateTime.Now.AddYears(-1);
            this.Status = Status.Normal;
        }
    }
}
