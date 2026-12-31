using Mc.Custom.Enum.YDYun;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    [BsonIgnoreExtraElements]
    public class MedalRewardRecord : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 勋章ID
        /// </summary>
        public long MedalID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string MedalName { get; set; }

        /// <summary>
        /// 勋章类型
        /// </summary>
        public MedalType MedalType { get; set; }

        public long MallID { get; set; }

        public long UID { get; set; }

        public string Mobile { get; set; }

        public string CardID { get; set; }

        public string CardNo { get; set; }

        /// <summary>
        /// 1:积分 2：游戏机会 3：券
        /// </summary>
        public int RewardType { get; set; }

        /// <summary>
        /// 奖励(积分额度,游戏次数,券ID)
        /// </summary>
        public string RewardValue { get; set; }

        /// <summary>
        /// 奖励名称
        /// </summary>
        public string RewardName { get; set; }

        /// <summary>
        /// 是否成功发放奖励
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 日志
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
