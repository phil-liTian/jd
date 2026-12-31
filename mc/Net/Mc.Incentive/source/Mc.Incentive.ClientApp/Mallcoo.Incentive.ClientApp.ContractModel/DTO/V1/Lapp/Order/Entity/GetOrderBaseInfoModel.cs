using Mc.Incentive.Entity;
using Mc.Incentive.Entity.Rule.Model;
using Mc.Incentive.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Order
{
    /// <summary>
    /// 满赠参与详情基本信息返回
    /// </summary>
    public class GetOrderBaseInfoModel
    {
        /// <summary>
        /// 满赠参与记录表主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 满赠基础规则名称
        /// </summary>
        public string IBRName { get; set; }

        /// <summary>
        /// 满赠详细规则名称
        /// </summary>
        public string IARName { get; set; }

        /// <summary>
        /// 满赠参与时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 满赠高级规则发放数量（代表领取啦几份满赠）
        /// </summary>
        public int SendIARCount { get; set; }

        /// <summary>
        /// 参与此满赠活动是否需要扣减积分值（true：需要扣减积分值）
        /// </summary>
        public bool IsSubtractScore { get; set; }

        /// <summary>
        /// 参与此满赠活动需扣减积分的值（正数），每份需要扣减的数量，总扣减是：SendIARCount * SubtractScore
        /// </summary>
        public int SubtractScore { get; set; }

        /// <summary>
        /// 发放的券
        /// </summary>
        public List<SendCoupon> SendCouponList { get; set; }

        /// <summary>
        /// 发放的抽奖机会
        /// </summary>
        public List<SendLottery> SendLotteryList { get; set; }

        /// <summary>
        /// 发放的积分
        /// </summary>
        public List<SendScore> SendScoreList { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStateType OrderState { get; set; }

        /// <summary>
        /// 发送状态
        /// </summary>
        public OrderSendStateType SendState { get; set; }

        /// <summary>
        /// 退单状态
        /// </summary>
        public ReturnOrderStateType ReturnOrderState { get; set; }

        #region 满赠详细规则中配置的赠品内容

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

        #endregion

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

        #region 规则设置

        #region 计算规则

        /// <summary>
        /// 活动期间累计消费
        /// </summary>
        public bool IsActivityHeapConsume { get; set; }

        /// <summary>
        /// 每日累计消费
        /// </summary>
        public bool IsEverydayHeapConsume { get; set; }

        /// <summary>
        /// 单笔消费
        /// </summary>
        public bool IsSingleConsume { get; set; }

        #endregion

        #region 参与时段

        /// <summary>
        /// 参与时段(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> WeekList { get; set; }

        /// <summary>
        /// 星期的组合中文描述
        /// </summary>
        public string WeekDesc { get; set; }

        /// <summary>
        /// 是否设置每日参与时段
        /// </summary>
        public bool IsSetDPTList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 每日可用时段的组合中文描述
        /// </summary>
        public string DPTDesc { get; set; }

        #endregion

        #region 计算方式

        /// <summary>
        /// 按消费额度
        /// </summary>
        public bool IsConsumeQuota { get; set; }

        /// <summary>
        /// 按消费金额
        /// </summary>
        public bool IsConsumeMoney { get; set; }

        /// <summary>
        /// 按消费积分
        /// </summary>
        public bool IsConsumeScore { get; set; }

        /// <summary>
        /// 按消费笔数
        /// </summary>
        public bool IsConsumeNumber { get; set; }

        #endregion

        #endregion

        /// <summary>
        /// 是否和查询商场是统一子集团
        /// </summary>
        public bool IsSameSubGroup { get; set; }

        /// <summary>
        /// 是否是当前查询商场
        /// </summary>
        public bool IsCurrentMall { get; set; }
    }

    public class GetOrderBaseInfoResponse : LappResponse<GetOrderBaseInfoModel> { }
}
