using System;
using System.Collections.Generic;
using Mc.Incentive.Enum;

namespace Mc.Incentive.Service.ContractModel.DTO.V1.Rule
{
    /// <summary>
    /// 满赠活动基础规则表
    /// </summary>
    public class IncentiveBaseRuleEntity : BaseEntityInt64
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 满赠规则名称
        /// </summary>
        public string Name { get; set; }

        #region 列表图片

        /// <summary>
        /// 列表图片（大图）
        /// </summary>
        public string PictureOne { get; set; }

        /// <summary>
        /// 列表图片（小图）
        /// </summary>
        public string PictureTow { get; set; }

        #endregion

        #region 启用时间

        /// <summary>
        /// 启用时间【开始】
        /// </summary>
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        public DateTime EnableEndTime { get; set; }

        #endregion

        #region 展示时间

        /// <summary>
        /// 展示时间【开始】
        /// </summary>
        public DateTime ShowBeginTime { get; set; }

        /// <summary>
        /// 展示时间【结束】
        /// </summary>
        public DateTime ShowEndTime { get; set; }

        #endregion

        /// <summary>
        /// 说明
        /// </summary>
        public string Explain { get; set; }

        /// <summary>
        /// 排序权重【数字越大，在C端列表页展示越靠前，不填则默认为0】
        /// </summary>
        public int Sort { get; set; }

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
        /// 是否设置每日参与时段
        /// </summary>
        public bool IsSetDPTList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTimeEntity> DPTList { get; set; }

        #endregion

        #region 支持额外参与机会

        /// <summary>
        /// 是否支持额外参与机会（默认false：不支持）
        /// </summary>
        public bool IsExtraChance { get; set; }

        /// <summary>
        /// 额外参与机会说明
        /// </summary>
        public string ExtraChanceExplain { get; set; }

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
        /// 规则层级
        /// </summary>
        public RuleLevelType RuleLevel { get; set; }

        /// <summary>
        /// 参与的商户集合
        /// </summary>
        public List<JoinShopEntity> JoinShopList { get; set; }

        /// <summary>
        /// 参与业态
        /// </summary>
        public List<JoinYeTaiEntity> JoinYeTaiList { get; set; }

        /// <summary>
        /// 参与街区
        /// </summary>
        public List<JoinStreetEntity> JoinStreetList { get; set; }

        /// <summary>
        /// 所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public IncentiveBaseRuleEntity()
        {
            DPTList = new List<DailyPartTimeEntity>();
            WeekList = new List<int>();
            Sort = 0;
            RuleLevel = RuleLevelType.Mall;
            JoinShopList = new List<JoinShopEntity>();
            JoinStreetList = new List<JoinStreetEntity>();
        }
    }
}