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
    /// 提货卷
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliveryCoupon : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 提货券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        #region 下单用户
        /// <summary>
        /// 下单用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 下单用户名称
        /// </summary>
        public string UName { get; set; }

        /// <summary>
        /// 下单用户电话
        /// </summary>
        public string UMobile { get; set; }
        #endregion

        ///// <summary>
        ///// 服务费率(%)
        ///// </summary>
        //public int SettlementRate { get; set; }

         //<summary>
         //提货卷使用状态(-2：不可用,-1：已过期,1:未使用,2：已使用,5：申请退款中,6：退款已审核,7：退款已完成)
         //</summary>
        public DeliveryCouponUseStatus UseStatus { get; set; }

        /// <summary>
        /// 提货卷付款状态
        /// </summary>
        public DeliveryCouponPayStatus PayStatus { get; set; }

        /// <summary>
        /// 状态修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 提货卷有限期开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartValidityTime { get; set; }

        /// <summary>
        /// 提货卷有限期结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndValidityTime { get; set; }

        /// <summary>
        /// 验证码,支付成功后赋值
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 使用提货券的商户ID
        /// </summary>
        public long? UsedShopID { get; set; }

        /// <summary>
        /// 使用时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UsedTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 经办人id
        /// </summary>
        public long? OperatorID { get; set; }

        /// <summary>
        /// 经办人
        /// </summary>
        public string OperatorName { get; set; }

        ///// <summary>
        ///// 应用类型
        ///// </summary>
        //public AppType AppType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public DeliveryCoupon()
        {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            this.UseStatus = DeliveryCouponUseStatus.UnUse;
            this.CreateTime = DateTime.Now;
            this.PayStatus = DeliveryCouponPayStatus.PaySuccess;
        }
    }
}
