using Mc.Incentive.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Other
{
    /// <summary>
    /// 库存回滚任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InventoryRollbackTask : IAutoIncr<string>
    {
        /// <summary>
        ///主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        ///// <summary>
        ///// 商场ID
        ///// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 满赠基础规则主键ID
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠详细规则主键ID
        /// </summary>
        public long IARID { get; set; }
        
        /// <summary>
        /// 需要回滚的库存（正数）
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 任务执行次数
        /// </summary>
        public int ExcuteCount { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 状态状态（删除 | -1    表示此任务执行成功）
        /// </summary>
        public StateType State { get; set; }
    }
}
