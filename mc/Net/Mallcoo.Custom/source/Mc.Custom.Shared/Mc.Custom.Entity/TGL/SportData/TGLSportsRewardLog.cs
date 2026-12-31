using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Mc.Custom.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL.SportData
{
    /// <summary>
    /// 跑步运动奖励记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TGLSportsRewardLog : LIDEntity
    {

        /// <summary>
        /// 运动 奖励规则唯一编码（阶梯奖励所用）
        /// </summary>
        public string SportsRewardRuleNo { get; set; }

        /// <summary>
        /// 当前奖励等级（阶梯奖励）累计里程（单位：公里）
        /// </summary>
        public int SportDistance { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 是否已奖励
        /// </summary>
        public bool IsReward { get; set; }

        /// <summary>
        /// 奖励状态
        /// </summary>
        public RewardStatus RewardStatus { get; set; }

        /// <summary>
        /// 奖励记录日志
        /// </summary>
        public List<SportRewardLog> RewardLogList { get; set; }

        /// <summary>
        /// 最后一次操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 入表时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }

    public class SportRewardLog {

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType RewardType { get; set; }

        /// <summary>
        /// 奖励名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 奖励数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 奖励是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrorMsg { get; set; }
    }

    /// <summary>
    /// 奖励类型
    /// </summary>
    public enum RewardType
    {
        /// <summary>
        /// 
        /// </summary>
        [Description("积分")]
        Bonus = 1,
        /// <summary>
        /// 
        /// </summary>
        [Description("抽奖机会")]
        Game = 2,
        /// <summary>
        /// 
        /// </summary>
        [Description("券")]
        Coupon = 3,


    }
}
