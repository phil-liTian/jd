using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.QROpenMallCard
{
    /// <summary>
    /// 二维码开卡送礼 - 配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QROpenMallCardSendGiftConfig : LBaseMPEntity
    {
        /// <summary>
        /// 配置编号 - 发券用
        /// </summary>
        public string ConfigNo { get; set; }
        /// <summary>
        /// 是否为单码模式
        /// </summary>
        public bool IsSingelQR { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 活动名额
        /// </summary>
        public int Num { get; set; }
        /// <summary>
        /// 已开卡名额
        /// </summary>
        public int OpenNum { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BGImage { get; set; }
        /// <summary>
        /// 富文本信息
        /// </summary>
        public string Info { get; set; }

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

        /// <summary>
        /// 状态
        /// </summary>
        public BasicStatus Status { get; set; }

        /// <summary>
        /// 单码模式时的二维码内容
        /// </summary>
        public string QRData { get; set; }

        #region 奖励信息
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

        #endregion
    }
}
