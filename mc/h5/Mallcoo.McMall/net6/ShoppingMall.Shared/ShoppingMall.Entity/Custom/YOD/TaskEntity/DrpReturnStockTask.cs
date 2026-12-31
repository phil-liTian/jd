using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{
    /// <summary>
    /// 库存退还任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpReturnStockTask : Repository.IEntity.IAutoIncr<long>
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
        /// 退库存类型 0 单个sku 退还  1 订单取消 2 退款 3| 批量定制取消
        /// </summary>
        public int ReturnType { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 1 猫酷  2 分销经销商
        /// </summary>
        public int StockType { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 分销商品skuID
        /// </summary>
        public long SkuID { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnItemID { get; set; }

        /// <summary>
        /// 批次ID
        /// </summary>
        public long StockItemID { get; set; }

        /// <summary>
        /// 电商商品sku
        /// </summary>
        public string RefSkuID { get; set; }

        /// <summary>
        /// 退还数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 是否是批量定制单的取消
        /// </summary>
        public bool IsBatchCustomOrder { get; set; } = false;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public string Msg { get; set; }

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
        /// 执行状态 1 不可执行 2 待执行 3 执行中 10 执行成功 99 执行失败
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }


        /// <summary>
        /// 
        /// </summary>
        public DrpReturnStockTask() {
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderTradeID"></param>
        /// <param name="uid"></param>
        /// <param name="stockType"></param>
        /// <param name="productID"></param>
        /// <param name="skuID"></param>
        /// <param name="refSkuID"></param>
        /// <param name="quantity"></param>
        public DrpReturnStockTask(long mallID, long orderTradeID, long uid, int stockType, long productID, long skuID, long stockItemID,long returnItemID, string refSkuID, int quantity,bool isBatchCustomOrder=false)
        {
            MallID = mallID;
            OrderTradeID = orderTradeID;
            UID = uid;
            StockType = stockType;
            ProductID = productID;
            SkuID = skuID;
            RefSkuID = refSkuID;
            Quantity = quantity;
            StockItemID = stockItemID;
            ReturnItemID = returnItemID;
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
            IsBatchCustomOrder = isBatchCustomOrder;
        }



    }

}
