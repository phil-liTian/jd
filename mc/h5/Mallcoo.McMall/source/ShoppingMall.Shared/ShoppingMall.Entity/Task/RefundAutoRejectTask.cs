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
    /// 售后单自动驳回任务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RefundAutoRejectTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }
       
        /// <summary>
        /// 驳回原因
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        ///  自动驳回任务执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AutoRejectTime{ get; set; }
        
        /// <summary>
        /// 执行信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 状态 - 获取到数据之后就删除
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }
        #region other

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #endregion

        public RefundAutoRejectTask()
        {
            this.CreateTime = DateTime.Now;
            this.UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }
    }
}
