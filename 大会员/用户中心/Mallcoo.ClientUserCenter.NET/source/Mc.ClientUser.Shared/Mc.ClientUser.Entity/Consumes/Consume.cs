using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.Consumes
{
    /// <summary>
    ///消费表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Consume : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///内部交易编号
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 业务关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 唯一标识
        /// </summary>
        //public string UniqueIdentify { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 第三方商户编号
        /// </summary>
        public string ShopCode { get; set; }
        /// <summary>
        /// 交易金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNO { get; set; }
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
        /// 用户提交时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SubmitTime { get; set; }

        /// <summary>
        ///是否整单
        /// </summary>
        public bool IsComplate { get; set; }
        /// <summary>
        /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付,6：线下CRM，7：新美大(美团),8:支付宝天猫云mall，9:微信商圈，10:积分商场，11:买单系统）
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 消费积分来源
        /// </summary>
        public ConsBonusOrigin ConsBonusOrigin { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>~
        public PayType PayType { get; set; }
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
        /// <summary>
        /// 是否已写入队列
        /// </summary>
        public bool IsMQ { get; set; }
        /// <summary>
        /// 写入Mq 的异常
        /// </summary>
        public string MQErr { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 预留拓展字段
        /// </summary>
        public string Other { get; set; }
        /// <summary>
        ///订单总金额=应付金额+优惠金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }

        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 消费小票图片集合
        /// </summary>
        public List<string> ConsumePhotoList { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime? InvalidTime { get; set; }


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
        #endregion

        /// <summary>
        /// 支付宝消费积分活动倍数
        /// </summary>
        public double? Multiplier { get; set; }


        /// <summary>
        /// 是否不积分：1代表是，0代表否
        /// </summary>
        public int? NotBonus { get; set; }

        public Consume()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            DataStatus = DataStatus.Normal;
        }
    }
}
