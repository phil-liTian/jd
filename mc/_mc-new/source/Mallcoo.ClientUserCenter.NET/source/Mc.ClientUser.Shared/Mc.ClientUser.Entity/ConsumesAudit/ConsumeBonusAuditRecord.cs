using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 消费积分审计记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeBonusAuditRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 消费积分审计任务ID
        /// </summary>
        public long TaskID { get; set; }
        /// <summary>
        /// 消费积分单ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        #region 用户会员信息
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }
        #endregion
        #region 消费积分相关信息
        /// <summary>
        /// 积分时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// ShopCode
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 消费小票图片集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public Enum.PayType PayType { get; set; }
        /// <summary>
        /// 备注(来源于消费积分表)
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 消费支付明细
        /// </summary>
        #region 支付优惠相关字段
        public List<ConsumePayModel> ConsumePayList { get; set; }
        /// <summary>
        /// 消费优惠明细
        /// </summary>
        public List<ConsumePromotionModel> ConsumePromotionList { get; set; }
        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double OrderTotalAmount { get; set; }
        /// <summary>
        /// 优惠总金额
        /// </summary>
        public double PromotionTotalAmount { get; set; } 
        #endregion
        #endregion
        #region 审计信息
        /// <summary>
        /// 与审计消费时间是否相等
        /// </summary>
        public bool TradeTimeIsEqual { get; set; }
        /// <summary>
        /// 与审计金额是否相等
        /// </summary>
        public bool AmountIsEqual { get; set; }
        /// <summary>
        /// 与审计商户是否相等
        /// </summary>
        public bool ShopIsEqual { get; set; }
        /// <summary>
        /// 与审计交易流水号是否相等
        /// </summary>
        public bool TradeSerialNoIsEqual { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditTradeTime { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public double AuditAmount { get; set; }
        /// <summary>
        ///商家ID
        /// </summary>
        public long? AuditShopID { get; set; }
        /// <summary>
        /// 商家名称
        /// </summary>
        public string AuditShopName { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string AuditTradeSerialNo { get; set; }
        /// <summary>
        /// 审计人ID
        /// </summary>
        public long AuditorID { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditor { get; set; }
        /// <summary>
        /// 审计时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime AuditTime { get; set; }
        /// <summary>
        /// 审计状态
        /// </summary>
        public ConsumeBonusAuditStatus AuditStatus { get; set; }
        /// <summary>
        /// 审计结果
        /// </summary>
        public ConsumeBonusAuditResult AuditResult { get; set; }
        /// <summary>
        /// 审计补充错误类型名称集合
        /// </summary>
        public List<string> AuditErrorTypeNameList { get; set; }
        #endregion
        /// <summary>
        /// 是否锁定
        /// </summary>
        public bool IsLock { get; set; }
        /// <summary>
        /// 锁定人ID
        /// </summary>
        public long LockPeopleID { get; set; }
        /// <summary>
        /// 锁定人
        /// </summary>
        public string LockPeopleor { get; set; }
        /// <summary>
        /// 锁定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LockTime{ get; set; }
        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public ConsumeBonusAuditRecord()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            AuditStatus = ConsumeBonusAuditStatus.WaitAudit;
        }
    }
}
