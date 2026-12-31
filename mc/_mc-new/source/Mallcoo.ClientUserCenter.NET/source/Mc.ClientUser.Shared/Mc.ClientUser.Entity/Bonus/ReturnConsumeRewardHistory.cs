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
    /// 退消费奖励记录单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ReturnConsumeRewardHistory : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        #region 单据部分

        /// <summary>
        /// 消费积分表关联ID
        /// </summary>
        public long ConsBonusHistoryID { get; set; }
        /// <summary>
        /// 退货退积分表关联ID
        /// </summary>
        public long ReturnBonusHistoryID { get; set; }
        /// <summary>
        /// 当前退单ID
        /// </summary>
        public long CurrentReturnID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeID { get; set; }
        #endregion
        /// <summary>
        /// 奖励ID
        /// </summary>
        public long RewardID { get; set; }
        /// <summary>
        /// 奖励名称
        /// </summary>
        public string RewardName { get; set; }
        /// <summary>
        /// 奖励内容
        /// </summary>
        public string RewardCentent { get; set; }
        /// <summary>
        /// 退货渠道
        /// </summary>
        public ReturnChannelType ReturnChannel { get; set; }
        /// <summary>
        /// 奖励类型
        /// </summary>
        public ReturnRewardType RewardType { get; set; }
        /// <summary>
        /// 发放渠道
        /// </summary>
        public DistributionChannel DistributionChannel { get; set; }
        /// <summary>
        /// 退还结果
        /// </summary>
        public ReturnResult ReturnResult { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// IMS事件ID
        /// </summary>
        public string EventSerialNo { get; set; }

        #region 券部分
        /// <summary>
        /// 券表关联ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券三级渠道ID
        /// </summary>
        public string CouponBussinessID { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string CouponVCode { get; set; }

        #endregion

        #region 积分部分
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 关联积分唯一单号
        /// </summary>
        public string BonusRefID { get; set; }
        /// <summary>
        /// 积分BussinessID
        /// </summary>
        public string BonusBussinessID { get; set; }
        /// <summary>
        /// 积分动作
        /// </summary>
        public BonusAction BonusAction { get; set; }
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
        /// 构造函数
        /// </summary>
        public ReturnConsumeRewardHistory()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            ReturnChannel = ReturnChannelType.Backstage;
        }
    }
}
