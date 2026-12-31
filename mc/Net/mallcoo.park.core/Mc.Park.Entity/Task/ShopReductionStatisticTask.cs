using Mc.Park.Enum.Task;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车减免统计任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopReductionStatisticTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        ///  对应停车费权益唯一码
        /// </summary>
        public long ShopReductionID { get; set; }

        /// <summary>
        /// Action: 0 (新增)  1 (减少)
        /// </summary>
        public int Action { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public ProcessState ProcessState { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ShopReductionStatisticTask()
        {
            ProcessState = ProcessState.Wait;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
