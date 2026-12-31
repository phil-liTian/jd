using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 订单用户选择 预约相关数据记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderPrePickUpRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 订单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        ///  预约提货 时间
        /// </summary>
        public int PickUpDay { get; set; }

        /// <summary>
        /// 预约提货 初始时段
        /// </summary>
        public string PickUpStartTime { get; set; }

        /// <summary>
        ///  预约提货 结束时段
        /// </summary>
        public string PickUpEndTime { get; set; }

        /// <summary>
        ///  预约提货 自提点
        /// </summary>
        public long PickUpAddrID { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportForm { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrderPrePickUpRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        public OrderPrePickUpRecord(long mallID, long orderTradeID) : this()
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
        }


    }
}
