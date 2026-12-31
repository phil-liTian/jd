using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Tiktok
{
    /// <summary>
    /// 抖音小程序 退单信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TiktokAppletRefund : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public TiktokAppletRefund()
        {
            Status = Status.Normal;
        }


        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }


        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 猫酷退单ID
        /// </summary>
        public long RefundOrderID { get; set; }

        /// <summary>
        /// 猫酷支付中心退单ID
        /// </summary>
        public string PayRefundOrderID { get; set; }

        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 用户 OpenID
        /// </summary>
        public string OpenID { get; set; }


        /// <summary>
        /// 退款来源：
        /// 1：用户发起退款
        /// 3：过期自动退
        /// 4:   抖音客服退款
        /// 5：预约失败自动退款
        /// </summary>
        public int RefundSource { get; set; }

        /// <summary>
        /// 抖音开平侧退款单号
        /// </summary>
        public string TiktokRefundID { get; set; }

        /// <summary>
        /// 是否需要退款审核：
        /// 1：需要退款审核
        /// 2：不需要退款审核
        /// 不需要退款审核，则无需再调用退款审核结果同步接口
        /// </summary>
        public int NeedRefundAudit { get; set; }

        /// <summary>
        /// 退款审核的最后期限，超过该期限无需商家审核，自动退款，13 位时间戳，单位毫秒 
        /// 通常是3天(从退款发起时间开始算)
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundAuditDeadline { get; set; }

        /// <summary>
        /// 退款创建时间，13 位时间戳，单位毫秒
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateRefundTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }
}
