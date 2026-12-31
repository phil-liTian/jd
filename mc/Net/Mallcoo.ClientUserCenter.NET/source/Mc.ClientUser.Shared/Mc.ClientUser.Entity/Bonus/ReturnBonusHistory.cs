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
    /// 退货退积分记录单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnBonusHistory : IEntity<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 单据部分
        /// <summary>
        /// 商场ID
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
        ///会员卡No
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 用户手机
        /// </summary>
        public string Mobile { get; set; }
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
        public double ConsumeAmount { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TradeTime { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 退金额
        /// </summary>
        public double ReturnAmount { get; set; }
        /// <summary>
        /// 是否已经补差价
        /// </summary>
        public bool IsAmountDifference { get; set; }
        /// <summary>
        /// 整单异步处理状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 单据异常提示
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 退单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderStartTime { get; set; }
        /// <summary>
        /// 退单完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OrderFinishTime { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        /// <summary>
        /// 交易流水号（监听盒子生成的唯一的交易流水号）
        /// </summary>
        public string TradeSerialNo { get; set; }
        /// <summary>
        /// 重试执行次数
        /// </summary>
        public int SyncTimes { get; set; }
        /// <summary>
        /// 外部退货单号
        /// </summary>
        public string ReturnSerialNo { get; set; }
        /// <summary>
        /// 渠道
        /// </summary>
        public ReturnChannelType Channel { get; set; }
        /// <summary>
        /// 第三方ID
        /// </summary>
        public string ThirdPartyID { get; set; }
        /// <summary>
        /// 第三方名称
        /// </summary>
        public string ThirdPartyName { get; set; }
        #endregion

        #region 积分部分
        /// <summary>
        /// 消费积分表关联ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        /// <summary>
        /// 积分异步处理状态
        /// </summary>
        public SyncState BonusSyncState { get; set; }
        /// <summary>
        /// 退积分异常状态码
        /// </summary>
        public int BonusErrCode { get; set; }
        /// <summary>
        /// 退积分异常提示
        /// </summary>
        public string BonusErrMsg { get; set; }
        /// <summary>
        /// 扣除消费积分
        /// </summary>
        public double ComsumeBonus { get; set; }

        /// <summary>
        /// 实际扣除积分
        /// </summary>
        public double RealBonus { get; set; }
        /// <summary>
        /// 积分差值
        /// </summary>
        public double BonusDifference { get; set; }
        /// <summary>
        /// 积分差价
        /// </summary>
        public double BonusAmountDifference { get; set; }
        ///// <summary>
        ///// 退积分创建时间
        ///// </summary>
        //public DateTime? BonusOrderStartTime { get; set; }
        ///// <summary>
        ///// 退积分完成时间
        ///// </summary>

        //public DateTime? BonusOrderFinishTime { get; set; }

        #endregion

        #region 满赠部分
        /// <summary>
        /// 券表关联ID
        /// </summary>
        //public string CouponID { get; set; }
        /// <summary>
        /// 券异步处理状态
        /// </summary>
        //public SyncState CouponSyncState { get; set; }
        /// <summary>
        /// 券差价
        /// </summary>
        //public double CouponDifference { get; set; }
        /// <summary>
        /// 扣除满赠积分
        /// </summary>
        //public double GiftBonus { get; set; }
        ///// <summary>
        ///// 退券创建时间
        ///// </summary>
        //public DateTime? CouponOrderStartTime { get; set; }
        ///// <summary>
        ///// 退券完成时间
        ///// </summary>

        //public DateTime? CouponOrderFinishTime { get; set; }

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
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion

        /// <summary>
        /// 是否需要补差价（AliPay专用）
        /// </summary>
        public bool IsBonusNeedDifference { get; set; }

        /// <summary>
        /// 当前退单ID(亿为开始)
        /// </summary>
        public long CurrentReturnID { get; set; }

        /// <summary>
        /// 会员卡当前卡等级ID
        /// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 奖励差价
        /// </summary>
        public double RewardDifference { get; set; }
        /// <summary>
        /// 是否已补奖励差价
        /// </summary>
        public bool IsRewardDifference { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public DataStatus DataStatus { get; set; }
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime? InvalidTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 付费明细（支付方式）
        /// </summary>
        public List<ConsumePayModel> ConsumePayList { get; set; }


        public ReturnBonusHistory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            SyncState = SyncState.Processing;
            BonusSyncState = SyncState.Processing;
            OrderStartTime = DateTime.Now;
        }
    }
}
