using Mc.Incentive.Entity.Rule.Model;
using Mc.Incentive.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 满赠活动高级规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveAdvancedRule : BaseEntity_Long
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID【集团满赠有值】
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 满赠基础规则ID(IncentiveBaseRule._id)
        /// </summary>
        public long IBRID { get; set; }

        /// <summary>
        /// 满赠活动高级规则名称
        /// </summary>
        public string Name { get; set; }

        #region 消费限制（金额/积分、笔数）
        /// <summary>
        /// 消费金额最小值【消费金额大于等于XX元】
        /// </summary>
        public double ConsumeMoney { get; set; }

        /// <summary>
        /// 消费金额最大值【消费金额小于等于XX元】
        /// </summary>
        public double ConsumeMoneyMax { get; set; }

        /// <summary>
        /// 消费积分最小值【消费积分大于等于XX】
        /// </summary>
        public double ConsumeScore { get; set; }

        /// <summary>
        /// 消费积分最大值【消费积分小于等于XX】
        /// </summary>
        public double ConsumeScoreMax { get; set; }

        /// <summary>
        /// 消费笔数最小值【消费笔数大于等于XX笔】
        /// </summary>
        public int ConsumeNumber { get; set; }

        /// <summary>
        /// 消费笔数最大值【消费笔数小于等于XX笔】
        /// </summary>
        public int ConsumeNumberMax { get; set; }
        #endregion

        /// <summary>
        /// 参与名额
        /// </summary>
        public int JoinCount { get; set; }

        /// <summary>
        /// 剩余参与名额
        /// </summary>
        public int StoreOverJoinCount { get; set; }

        /// <summary>
        /// 隐藏参与名额（true：隐藏，false：不隐藏）
        /// </summary>
        public bool HideJoinCount { get; set; }

        /// <summary>
        /// 是否为全会员等级可参与（后台设置会员卡等级时冗余）
        /// 若勾选了所有会员卡等级，则此处为ture，否则为false
        /// </summary>
        public bool IsAllCardType { get; set; }

        /// <summary>
        /// 参于的会员卡类型集合
        /// </summary>
        public List<JoinCardType> JoinCardTypeList { get; set; }

        /// <summary>
        /// 参与此满赠活动是否需要扣减积分值（true：需要扣减积分值）
        /// </summary>
        public bool IsSubtractScore { get; set; }

        /// <summary>
        /// 参与此满赠活动需扣减积分的值（正数）
        /// </summary>
        public int SubtractScore { get; set; }

        /// <summary>
        /// 参与次数限制类型
        /// </summary>
        public JoinCountLimitType JoinCountLimit { get; set; }

        /// <summary>
        /// 参与次数的限制数量
        /// </summary>
        public int JoinLimitCount { get; set; }

        /// <summary>
        /// 领取限制
        /// </summary>
        public ReceiveLimitType ReceiveLimit { get; set; }

        /// <summary>
        /// 领取限制的限制数量
        /// </summary>
        public int ReceiveLimitCount { get; set; }

        /// <summary>
        /// 是否赠送积分
        /// </summary>
        public bool IsSendScore { get; set; }

        /// <summary>
        /// 赠送积分的数量
        /// </summary>
        public int SendScore { get; set; }

        /// <summary>
        /// 是否赠送抽奖机会
        /// </summary>
        public bool IsSendLottery { get; set; }

        /// <summary>
        /// 参与的抽奖
        /// </summary>
        public List<JoinLottery> JoinLotteryList { get; set; }

        /// <summary>
        /// 是否赠送券
        /// </summary>
        public bool IsSendCoupon { get; set; }

        /// <summary>
        /// 参与的券规则
        /// </summary>
        public List<JoinCoupon> JoinCouponList { get; set; }

        /// <summary>
        /// 参与活动小票
        /// </summary>
        public JoinActivityTicket JoinActivityTicket { get; set; }

        /// <summary>
        /// 权重排序（数字越大的排在越前面）
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public IncentiveAdvancedRule()
        {
            JoinLotteryList = new List<JoinLottery>();
            JoinCouponList = new List<JoinCoupon>();
        }
    }
}