using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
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
    /// 消费积分历史
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsBonusHistory : IAutoIncr<long>
    { /// <summary>
      /// 编号
      /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///商家ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>】
        public string ShopName { get; set; }
        /// <summary>
        /// 商户编号（ShopID、ShopCode）
        /// </summary>
        public string ShopCode { get; set; }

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

        #region 消费积分相关
        /// <summary>
        ///业态ID
        /// </summary>
        public int? CommercialTypeID { get; set; }

        /// <summary>   
        /// 业态名称
        /// </summary>
        public string CommercialTypeName { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 实际消费金额
        /// </summary>
        public double RealAmount { get; set; }
        /// <summary>
        /// 已退消费金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 已退消费积分
        /// </summary>
        public double ReturnBonus { get; set; }
        /// <summary>
        /// 退货单lock
        /// </summary>
        public bool ReturnLock { get; set; }
        /// <summary>
        /// 退单状态
        /// </summary>
        public ConsRefundType ConsRefundType { get; set; }
        /// <summary>
        /// 是否参与满赠 
        /// </summary>
        public bool IsJoinReturn { get; set; }
        /// <summary>
        /// 当前处理的退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }

        /// <summary>
        /// 积分消费比例
        /// </summary>
        public double Scale { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceID { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }
        /// <summary>
        /// 应用渠道ID
        /// </summary>
        public string AppChannelID { get; set; }
        /// <summary>
        /// 应用渠道名称
        /// </summary>
        public string AppChannelName { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        #endregion

        /// <summary>
        /// 积分类型
        /// </summary>
        public BonusAction BonusAction { get; set; }
        /// <summary>
        /// 第三个CRM系统，是否拍照积分只使用审批功能
        /// </summary>
        public bool IsOnlyMark { get; set; }
        /// <summary>
        ///积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 实际积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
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

        #region 积分审核字段
        /// <summary>
        /// 期望积分
        /// </summary>
        public double DesiredBonus { get; set; }
        /// <summary>
        /// 积分审核状态
        /// </summary>
        public BonusVerifyStatus? AuditStatus { get; set; }
        /// <summary>
        /// 积分审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AuditorTime { get; set; }
        #endregion
        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime? InvalidTime { get; set; }
        /// <summary>
        /// 备注(作废原因)
        /// </summary>
        public string InvalidDesc { get; set; }

        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public BonusAsyncStatus? BonusAsyncStatus { get; set; }

        #region 外币

        /// <summary>
        /// 录入单据币种
        /// </summary>
        public Currency? Currency { get; set; }

        /// <summary>
        /// 录入的外币金额
        /// </summary>
        public double CurrencyAmount { get; set; }

        /// <summary>
        /// 录入外币汇率(1人民币=xxx币种)
        /// </summary>
        public decimal ExchangeRate { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ConsBonusHistory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ReturnLock = false;
            IsJoinReturn = false;
            ConsRefundType = ConsRefundType.UnRefund;
            AuditStatus = Enum.BonusVerifyStatus.Normal;
            DataStatus = DataStatus.Normal;
        }
    }
}
