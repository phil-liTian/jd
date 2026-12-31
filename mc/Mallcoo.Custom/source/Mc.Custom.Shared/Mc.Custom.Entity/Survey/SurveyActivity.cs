using Mc.Custom.Enum.Survey;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Survey
{
    /// <summary>
    /// 问卷活动
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SurveyActivity : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方问卷的ID
        /// </summary>
        public string SurveyId { get; set; }

        /// <summary>
        /// 第三方问卷的来源
        /// </summary>
        public string SourceId { get; set; }
        /// <summary>
        /// 第三方问卷成功跳转验证key
        /// </summary>

        public string SignKey { get; set; }
        /// <summary>
        /// 问卷名称
        /// </summary>
        public string SurveyName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        #region 奖励规则
        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }


        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 奖励游戏机会(新)
        /// </summary>
        public bool IsRewardGameV2 { get; set; }

        /// <summary>
        /// 游戏(新)
        /// </summary>
        public List<RewardGame> RewardGameV2List { get; set; }

        /// <summary>
        /// 奖励上限
        /// </summary>
        public int RewardUpperLimit { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public SurveyStatus Status { get; set; }
        #endregion
        #region  操作记录
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion 
        /// <summary>
        /// 份数
        /// </summary>
        public long? Count { get; set; }
    }
    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }
        /// <summary>
        /// 类型id
        /// </summary>
        public int TypeId { get; set; } = 0;

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 游戏地址
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券编码
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 券种类
        /// </summary>
        [BsonIgnore]
        public CouponCenter.Enum.CardVoucherType Type { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }
    }


}
