// using Mc.Incentive.Entity;
// using Mc.Incentive.Entity.Rule.Model;
// using Mc.Incentive.Enum;
// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
// {
//     /// <summary>
//     /// 该满赠对应的活动规则列表视图实体
//     /// </summary>
//     public class GetIARListByIBRIDModel
//     {
//         /// <summary>
//         /// 满赠详细规则主键ID
//         /// </summary>
//         public long ID { get; set; }
//
//         /// <summary>
//         /// 满赠详细规则名称
//         /// </summary>
//         public string Name { get; set; }
//
//         /// <summary>
//         /// 消费金额【消费金额大于等于XX元】
//         /// </summary>
//         public double ConsumeMoney { get; set; }
//
//         /// <summary>
//         /// 消费积分【消费积分大于等于XX】
//         /// </summary>
//         public double ConsumeScore { get; set; }
//
//         /// <summary>
//         /// 消费笔数【消费笔数大于等于XX笔】
//         /// </summary>
//         public int ConsumeNumber { get; set; }
//
//         /// <summary>
//         /// 参与名额
//         /// </summary>
//         public int JoinCount { get; set; }
//
//         /// <summary>
//         /// 剩余参与名额
//         /// </summary>
//         public int StoreOverJoinCount { get; set; }
//
//         /// <summary>
//         /// 是否为全会员等级可参与（后台设置会员卡等级时冗余）
//         /// 若勾选了所有会员卡等级，则此处为ture，否则为false
//         /// </summary>
//         public bool IsAllCardType { get; set; }
//
//         /// <summary>
//         /// 参于的会员卡类型集合
//         /// </summary>
//         public List<JoinCardType> JoinCardTypeList { get; set; }
//
//         /// <summary>
//         /// 会员卡集合的中文描述
//         /// </summary>
//         public string JoinCardTypeDesc { get; set; }
//
//         /// <summary>
//         /// 参与此满赠活动是否需要扣减积分值（true：需要扣减积分值）
//         /// </summary>
//         public bool IsSubtractScore { get; set; }
//
//         /// <summary>
//         /// 参与此满赠活动需扣减积分的值
//         /// </summary>
//         public int SubtractScore { get; set; }
//
//         /// <summary>
//         /// 参与次数限制类型
//         /// </summary>
//         public JoinCountLimitType JoinCountLimit { get; set; }
//
//         /// <summary>
//         /// 参与限制数量
//         /// </summary>
//         public int JoinLimitCount { get; set; }
//
//         /// <summary>
//         /// 剩余总的额外参与机会数量
//         /// </summary>
//         public int StoreOverExtraChanceCount { get; set; }
//
//         /// <summary>
//         /// 领取限制
//         /// </summary>
//         public ReceiveLimitType ReceiveLimit { get; set; }
//
//         /// <summary>
//         /// 领取限制的限制数量
//         /// </summary>
//         public int ReceiveLimitCount { get; set; }
//
//         /// <summary>
//         /// 是否赠送积分
//         /// </summary>
//         public bool IsSendScore { get; set; }
//
//         /// <summary>
//         /// 赠送积分的数量
//         /// </summary>
//         public int SendScore { get; set; }
//
//         /// <summary>
//         /// 是否赠送抽奖机会
//         /// </summary>
//         public bool IsSendLottery { get; set; }
//
//         /// <summary>
//         /// 参与的抽奖
//         /// </summary>
//         public List<JoinLottery> JoinLotteryList { get; set; }
//
//         /// <summary>
//         /// 是否赠送券
//         /// </summary>
//         public bool IsSendCoupon { get; set; }
//
//         /// <summary>
//         /// 参与的券规则
//         /// </summary>
//         public List<JoinCoupon> JoinCouponList { get; set; }
//
//         /// <summary>
//         /// 参与活动小票
//         /// </summary>
//         public JoinActivityTicket JoinActivityTicket { get; set; }
//
//         /// <summary>
//         /// 参与活动小票的中文描述
//         /// </summary>
//         public string JoinActivityTicketDes { get; set; }
//
//         #region 规则设置
//
//         #region 计算规则
//
//         /// <summary>
//         /// 活动期间累计消费
//         /// </summary>
//         public bool IsActivityHeapConsume { get; set; }
//
//         /// <summary>
//         /// 每日累计消费
//         /// </summary>
//         public bool IsEverydayHeapConsume { get; set; }
//
//         /// <summary>
//         /// 单笔消费
//         /// </summary>
//         public bool IsSingleConsume { get; set; }
//
//         #endregion
//
//         #region 参与时段
//
//         /// <summary>
//         /// 参与时段(存储：1 [代表周一]，2 [代表周二]...)
//         /// </summary>
//         public List<int> WeekList { get; set; }
//
//         /// <summary>
//         /// 星期的组合中文描述
//         /// </summary>
//         public string WeekDesc { get; set; }
//
//         /// <summary>
//         /// 是否设置每日参与时段
//         /// </summary>
//         public bool IsSetDPTList { get; set; }
//
//         /// <summary>
//         /// 每日可用时段
//         /// </summary>
//         public List<DailyPartTime> DPTList { get; set; }
//
//         /// <summary>
//         /// 每日可用时段的组合中文描述
//         /// </summary>
//         public string DPTDesc { get; set; }
//
//         #endregion
//
//         #region 计算方式
//
//         /// <summary>
//         /// 按消费额度
//         /// </summary>
//         public bool IsConsumeQuota { get; set; }
//
//         /// <summary>
//         /// 按消费金额
//         /// </summary>
//         public bool IsConsumeMoney { get; set; }
//
//         /// <summary>
//         /// 按消费积分
//         /// </summary>
//         public bool IsConsumeScore { get; set; }
//
//         /// <summary>
//         /// 按消费笔数
//         /// </summary>
//         public bool IsConsumeNumber { get; set; }
//
//         #endregion
//
//         #endregion
//
//         /// <summary>
//         /// 满赠启用时间【开始】
//         /// </summary>
//         public DateTime EnableBeginTime { get; set; }
//
//         /// <summary>
//         /// 满赠启用时间【结束】
//         /// </summary>
//         public DateTime EnableEndTime { get; set; }
//
//         /// <summary>
//         /// 当前服务器时间
//         /// </summary>
//         public DateTime NowTime { get; set; }
//     }
//
//     public class GetIARListByIBRIDResponse : LappResponse<GetIARListByIBRIDModel> { }
//
//     public class GetIARListByIBRIDListResponse : LappResponse<List<GetIARListByIBRIDModel>> { }
// }
