using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 发货任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliveryTask: BaseEntity,Repository.IEntity.IAutoIncr<long>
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
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单类型 1 邮寄单; 2 出库单
        /// </summary>
        public int OrderType { get; set; }

        /// <summary>
        /// 订单Id- 邮寄单或出库单（CustomOrder.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单单号- 邮寄单或出库单
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 发货方联系人
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// 发货方手机号
        /// </summary>
        public string Moblie { get; set; }

        /// <summary>
        /// 发货方地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 任务执行信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 执行状态 1 待执行 2 已下单 3 已完成  ExecuteStatus
        /// </summary> 
        public int ExecuteStatus { get; set; }


        /// <summary>
        /// 运单号集合
        /// </summary>
        public List<string> WaybillNoList { get; set; }

        /// <summary>
        /// 物流类型 0：顺丰，1：京东快递，2：京东快运
        /// </summary>
        public int ExpressType { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

        /// <summary>
        ///  物流类型 
        /// </summary>
        public int LogisticyType { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public int Status { get; set; }

    }
}
