// using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;
// using Mc.Incentive.Entity;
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
//     /// 满赠详情主信息DTO实体
//     /// </summary>
//     public class GetIncentiveBaseInfoByIDModel
//     {
//         /// <summary>
//         /// 主键ID
//         /// </summary>
//         public long ID { get; set; }
//
//         /// <summary>
//         /// 满赠规则名称
//         /// </summary>
//         public string Name { get; set; }
//
//         /// <summary>
//         /// 列表图片（大图）
//         /// </summary>
//         public string PictureOne { get; set; }
//
//         /// <summary>
//         /// 列表图片（小图）
//         /// </summary>
//         public string PictureTow { get; set; }
//
//         /// <summary>
//         /// 启用时间【开始】
//         /// </summary>
//         public DateTime EnableBeginTime { get; set; }
//
//         /// <summary>
//         /// 启用时间【结束】
//         /// </summary>
//         public DateTime EnableEndTime { get; set; }
//
//         /// <summary>
//         /// 说明
//         /// </summary>
//         public string Explain { get; set; }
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
//         /// 每日可用时段
//         /// </summary>
//         public List<DailyPartTime> DPTList { get; set; }
//
//         #endregion
//
//         #region 支持额外参与机会
//         /// <summary>
//         /// 是否支持额外参与机会（默认false：不支持）
//         /// </summary>
//         public bool IsExtraChance { get; set; }
//
//         /// <summary>
//         /// 额外参与机会说明
//         /// </summary>
//         public string ExtraChanceExplain { get; set; }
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
//         /// 规则层级
//         /// </summary>
//         public RuleLevelType RuleLevel { get; set; }
//
//         /// <summary>
//         /// 参与的商户集合
//         /// </summary>
//         public List<JoinShopJoinYetaiModel> JoinShopList { get; set; }
//
//         /// <summary>
//         /// 参与业态
//         /// </summary>
//         public List<JoinYeTai> JoinYeTaiList { get; set; }
//     }
//
//     /// <summary>
//     /// 前端页面显示的商户实体（与其对应的业态联结）
//     /// </summary>
//     public class JoinShopJoinYetaiModel
//     {
//         /// <summary>
//         /// 业态名
//         /// </summary>
//         public string YeTaiName { get; set; }
//
//         /// <summary>
//         /// 该业态下所有的商户名
//         /// </summary>
//         public List<string> ShopNameList { get; set; }
//     }
//     public class GetIncentiveBaseInfoByIDResponse : LappResponse<GetIncentiveBaseInfoByIDModel>
//     {
//
//     }
// }
