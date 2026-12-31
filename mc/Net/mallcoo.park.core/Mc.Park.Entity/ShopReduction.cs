
using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 停车费减免（商户减免）
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ShopReduction : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 资金增减订单号
        /// </summary>
        public string FundInOutNo { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 操作身份
        /// </summary>
        public OperationIdentity OperationIdentity { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 车牌输入类型
        /// </summary>
        public int CarInput { get; set; }

        /// <summary>
        /// 停车缴费订单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 操作人账号ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人账号
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        public OperateType OperateType { get; set; }

        #region OperateType为Grant时有效字段

        /// <summary>
        /// 操作状态
        /// </summary>
        public RightsStatus Status { get; set; }

        /// <summary>
        /// 优惠编号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 是否结清
        /// </summary>
        public bool IsAll { get; set; }

        /// <summary>
        /// 停车费用
        /// </summary>
        public double OrderPrice { get; set; }

        #endregion

        /// <summary>
        /// 金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        #region OperateType为Increase和Decrease时有效字段

        /// <summary>
        /// 剩余金额
        /// </summary>
        public int LeftAmount { get; set; }

        #endregion
    }
}
