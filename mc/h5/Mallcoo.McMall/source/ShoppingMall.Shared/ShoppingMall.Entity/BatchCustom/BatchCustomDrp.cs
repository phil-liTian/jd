using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制-分佣表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BatchCustomDrp : Repository.IEntity.IAutoIncr<long>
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
        /// 1 下单 2 退单
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 支付交易单号(支付回调写入)
        /// </summary>
        public List<string> TransactionIds { get; set; }

        /// <summary>
        /// 退单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 分销相关数据
        /// </summary>
        public List<BatchCustomDrpItem> Items { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public BatchCustomDrp()
        {
            CreateTime = DateTime.Now;
            Type = 1;
            Items = new List<BatchCustomDrpItem>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="uid"></param>
        /// <param name="selfBuy"></param>
        public BatchCustomDrp(long mallID, long orderTradeID, long uid, bool selfBuy)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            UID = uid;
            CreateTime = DateTime.Now;
            Type = 1;
            Items = new List<BatchCustomDrpItem>();
        }
    }

    [BsonIgnoreExtraElements]
    public class BatchCustomDrpItem : DrpOrderCreateTaskItem
    {
        /// <summary>
        /// 已定制数量
        /// </summary>
        public int CustomQuantity { get; set; }

        /// <summary>
        /// 已定制金额
        /// </summary>
        public Decimal CustomAmount { get; set; }

        /// <summary>
        /// 已定制积分
        /// </summary>
        public Decimal CustomBonus { get; set; }
    }
}
