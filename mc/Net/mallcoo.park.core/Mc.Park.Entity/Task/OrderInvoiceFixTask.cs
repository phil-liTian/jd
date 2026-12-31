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
    /// 发票状态修复任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderInvoiceFixTask : IEntity<string>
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
        /// 轻用户
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发票编号
        /// </summary>
        public string InvoiceOrderNo { get; set; }

        /// <summary>
        /// 发票对应主键
        /// </summary>
        public string InvoiceOrderID { get; set; }

        /// <summary>
        /// 对应订单ID集合
        /// </summary>
        public List<long> OrderIDs { get; set; }

        /// <summary>
        /// 执行状态
        /// </summary>
        public ProcessState ProcessState { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextRunTime { get; set; }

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
        /// 版本
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int RunCount { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string Error { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public OrderInvoiceFixTask()
        {
            ProcessState = ProcessState.Wait;
            NextRunTime = DateTime.Now.AddMinutes(10);
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
