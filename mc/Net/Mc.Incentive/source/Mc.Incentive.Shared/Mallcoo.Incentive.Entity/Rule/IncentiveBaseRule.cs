using Mc.Incentive.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization;

namespace Mc.Incentive.Entity
{
    /// <summary>
    /// 满赠活动基础规则表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveBaseRule : BaseEntity_Long
    {
        /// <summary>
        /// 是否是集团商场
        /// </summary>
        /// <returns></returns>
        public bool IsGroup() => GroupID > 0 && LevelType == LevelType.Group;
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID【集团满赠有值】
        /// </summary>
        public long GroupID { get; set; }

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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableBeginTime { get; set; }

        /// <summary>
        /// 启用时间【结束】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnableEndTime { get; set; }
        #endregion

        #region 展示时间
        /// <summary>
        /// 展示时间【开始】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ShowBeginTime { get; set; }

        /// <summary>
        /// 展示时间【结束】
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        public List<DailyPartTime> DPTList { get; set; }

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

        #region 规则层级配置
        /// <summary>
        /// 规则层级
        /// </summary>
        public RuleLevelType RuleLevel { get; set; }

        /// <summary>
        /// 参与的商场集合
        /// </summary>
        public List<JoinMall> JoinMallList { get; set; } = new List<JoinMall>();

        /// <summary>
        /// 参与的商户集合
        /// </summary>
        public List<JoinShop> JoinShopList { get; set; }

        /// <summary>
        /// 参与业态
        /// </summary>
        public List<JoinYeTai> JoinYeTaiList { get; set; }

        /// <summary>
        /// 参与街区
        /// </summary>
        public List<JoinStreet> JoinStreetList { get; set; }

        #endregion

        /// <summary>
        /// 所属层级
        /// </summary>
        public LevelType LevelType { get; set; }

        /// <summary>
        /// 使用权重排序（控制子规则上的权重）
        /// </summary>
        public bool UseRank { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public IncentiveBaseRule()
        {
            DPTList = new List<DailyPartTime>();
            WeekList = new List<int>();
            Sort = 0;
            RuleLevel = RuleLevelType.Mall;
            JoinShopList = new List<JoinShop>();
            JoinStreetList = new List<JoinStreet>();
        }
    }
}
