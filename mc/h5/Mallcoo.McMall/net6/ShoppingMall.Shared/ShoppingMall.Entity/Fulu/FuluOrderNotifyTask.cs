using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Fulu
{
    /// <summary>
    /// 福禄订单结果通知
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FuluOrderNotifyTask : Repository.IEntity.IAutoIncr<long>
    {
        public FuluOrderNotifyTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 应用AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 福禄订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 交易完成时间，格式为：yyyy-MM-dd HH:mm:ss（必填）
        /// </summary>
        public string ChargeFinishTime { get; set; }

        /// <summary>
        /// 外部订单号--猫酷订单号
        /// </summary>
        public string OutOrderNo { get; set; }

        /// <summary>
        /// 订单状态：success-成功，processing-处理中，failed-失败，untreated-未处理（非必填）
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 充值描述
        /// </summary>
        public string RechargeDescription { get; set; }

        /// <summary>
        /// 商品Id（必填）
        /// </summary>
        public string ProductID { get; set; }

        /// <summary>
        /// 交易单价（必填）
        /// </summary>
        public string Price { get; set; }

        /// <summary>
        /// 购买数量（必填）
        /// </summary>
        public string BuyNum { get; set; }

        /// <summary>
        /// 运营商流水号（必填）
        /// </summary>
        public string OperatorSerialNumber { get; set; }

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
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }
    }
}
