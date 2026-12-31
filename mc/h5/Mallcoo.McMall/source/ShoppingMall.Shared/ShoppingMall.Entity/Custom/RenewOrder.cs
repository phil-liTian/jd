using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 续费订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RenewOrder : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 订单类型 1订单 2 续费 3 转库
        /// </summary>
        public RenewOrderType OrderType { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }


        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 续费单号
        /// </summary>
        public string ReOrderNo { get; set; }

        /// <summary>
        /// 续费月数 按照1年12月算
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// 续费数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 续费单状态
        /// </summary>
        public ReOrderStatus ReOrderStatus { get; set; }

        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 寄存方式UniqueID
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 免费时长(单位月)
        /// </summary>
        public decimal FreeDuration { get; set; }

        /// <summary>
        /// 寄存规则说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 寄存总费用
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// 超时天数
        /// </summary>
        public int OverDays { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }


        /// <summary>
        /// 开始回收时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RecycleDate { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 支付方式（支付宝、微信、平安付、……）
        /// 当只使用积分抵扣时，此列为 0(NoSelect)
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 寄存相关配置
        /// </summary>
        public ReOrderDeposit ReOrderDeposit { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string PayOrderNo { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 支付中心返回金额
        /// </summary>
        public decimal PayPrice { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 新酒窖ID
        /// </summary>
        public long NewCellarID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public RenewOrder()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ReOrderDeposit = new ReOrderDeposit();
        }
        public RenewOrder(long uid, string uname)
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Creator = uname;
            CreatorID = uid;
            Updator = uname;
            UpdatorID = uid;
            ReOrderDeposit = new ReOrderDeposit();
        }
    }

    /// <summary>
    /// 订单寄存配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReOrderDeposit
    {
        /// <summary>
        /// 最长时效 /年
        /// </summary>
        public int EffectTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费时间
        /// </summary>
        public int BillTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费 时间类型
        /// </summary>
        public DateTimePeriodType BillType { get; set; }

        /// <summary>
        /// 寄存超时 回收时间
        /// </summary>
        public int RecycleTime { get; set; }

        /// <summary>
        /// 寄存超时 回收时间类型
        /// </summary>
        public DateTimePeriodType RecycleType { get; set; }

        /// <summary>
        /// 寄存即将逾期 开始续费时间
        /// </summary>
        public int RenewTime { get; set; }

        /// <summary>
        /// 寄存即将逾期 开始续费时间类型
        /// </summary>
        public DateTimePeriodType RenewType { get; set; }

        /// <summary>
        /// 每瓶每年费用
        /// </summary>
        public decimal DepositFee { get; set; }
    }
}
