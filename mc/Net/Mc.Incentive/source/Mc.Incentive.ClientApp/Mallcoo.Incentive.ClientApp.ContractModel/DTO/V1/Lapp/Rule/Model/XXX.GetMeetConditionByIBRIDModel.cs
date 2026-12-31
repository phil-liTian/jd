// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Text;
// using System.Threading.Tasks;
//
// namespace Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule
// {
//     /// <summary>
//     /// 当前满足活动条件的消费的数据视图实体
//     /// </summary>
//     public class GetMeetConditionByIBRIDModel
//     {
//         /// <summary>
//         /// 满足条件的金额（没有为0）
//         /// </summary>
//         public double ConsumeMoney { get; set; }
//
//         /// <summary>
//         /// 满足条件的积分（没有为0）
//         /// </summary>
//         public double ConsumeScore { get; set; }
//
//         /// <summary>
//         /// 满足条件的消费笔数（没有为0）
//         /// </summary>
//         public int ConsumeNumber { get; set; }
//
//         /// <summary>
//         /// 满足条件的小票ID集合
//         /// </summary>
//         public List<long> SmallTicketIDList { get; set; }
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
//         /// <summary>
//         /// 是否存在仅限当日小票的高级规则，用户C端是否展示所有消费记录的控制
//         /// </summary>
//         public bool HasCurrentDayLimitAdvenceRule { get; set; }
//
//         #endregion
//     }
//
//     public class GetMeetConditionByIBRIDResponse : LappResponse<GetMeetConditionByIBRIDModel> { }
// }
