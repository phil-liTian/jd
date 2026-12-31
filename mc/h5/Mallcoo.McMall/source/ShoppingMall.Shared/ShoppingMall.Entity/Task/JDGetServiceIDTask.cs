using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// JD售后单获取任务表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JDGetServiceIDTask : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        
        /// <summary>
        /// 江湖订单号
        /// </summary>
        public string ThirdPartyOrderNo { get; set; }

        /// <summary>
        /// 江湖skuID
        /// </summary>
        public string ThirdPartySkuID { get; set; }

        public long UID { get; set; }

        public long OrderID { get; set; }

        public long OrderDetailID { get; set; }

        public long ReturnOrderID { get; set; }

        public long ReturnOrderDetailID { get; set; }

        //public List<JDSaleItem> JDSaleItems { get; set; }

        /// <summary>
        /// 售后申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        
        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExcuteCount { get; set; }
        
        /// <summary>
        /// 执行提示
        /// </summary>
        public string ExcuteMessage { get; set; }

        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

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
        
        public JDGetServiceIDTask()
        {
            ExcuteCount = 0;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }

    public class JDSaleItem
    {
        public long ReturnOrderID { get; set; }

        public long ReturnOrderDetailID { get; set; }
    }
}
