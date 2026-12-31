using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 打印酒标、寄存标
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PrintWinTagTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallId { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 发货方式  1 物流[打印酒标]； 2 寄存[打印寄存标]； 3 转库[打印寄存标]； 4 出库[打印酒标]；5 物流【预打印酒标】；6 出库【预打印酒标】
        /// </summary>
        public int DeliverType { get; set; }

        /// <summary>
        /// 定制单ID【邮寄单、寄存单、转库单、出库单】
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单商品ID
        /// </summary>
        public long CustomOrderSkuID { get; set; }

        /// <summary>
        /// 任务发起人ID
        /// </summary>
        public long PrintUserID { get; set; }

        /// <summary>
        /// 执行状态【1、排队中；2、处理中；3、处理成功；4、处理失败】
        /// </summary>
        public int ExecuteStatus { get; set; }

        /// <summary>
        /// 总共可执行次数
        /// </summary>
        public int ExecuteTotalCount { get; set; }

        /// <summary>
        /// 剩余可执行次数
        /// </summary>
        public int ExecuteRemainCount { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }
    }
}
