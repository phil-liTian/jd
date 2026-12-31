using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    /// <summary>
    /// 储值卡 兑换积分
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositExchangeOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public decimal Amount { get; set; }
        /// <summary>
        /// 兑换积分
        /// </summary>
        public double Bonus { get; set; }
        public long ShopID { get; set; }
        public string ShopName { get; set; }

        public DepositExchangeOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

    }
    /// <summary>
    /// 兑换单状态
    /// </summary>
    public enum DepositExchangeOrderStatus
    {
        /// <summary>
        /// 兑换失败
        /// </summary>
        [Description("兑换失败")]
        Fail = 0,
        /// <summary>
        /// 兑换成功
        /// </summary>
        [Description("兑换成功")]
        Success = 1,
        /// <summary>
        /// 核销成功
        /// </summary>
        [Description("核销成功")]
        VerificationSuccess = 2,
        /// <summary>
        /// 核销失败
        /// </summary>
        [Description("核销失败")]
        VerificationFail = 3,


    }


}
