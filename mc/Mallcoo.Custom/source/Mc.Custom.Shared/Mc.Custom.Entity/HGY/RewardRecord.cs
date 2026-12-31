using Mc.Custom.Enum.HGY;
using Mc.Custom.Enum.YDYun;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HGY
{
    [BsonIgnoreExtraElements]
    public class RewardRecord : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 记录no
        /// </summary>
        public string No { get; set; }

        /// <summary>
        /// 注册奖励规则ID
        /// </summary>
        public long RID { get; set; }

        /// <summary>
        /// 注册奖励规则名称
        /// </summary>
        public string RName { get; set; }

        /// <summary>
        /// 注册类别
        /// </summary>
        public long TypeID { get; set; }

        /// <summary>
        /// 注册类别名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 奖励列表
        /// </summary>
        public List<RewardItem> RewardList { get; set; }

        /// <summary>
        /// 奖励结果
        /// </summary>
        public RewardResult RewardResult { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 奖励时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RewardTime { get; set; }
    }

    public class RewardItem
    {
        /// <summary>
        /// 1:游戏 2：积分 3：券 4：标签  5卡级
        /// </summary>
        public RewardType RewardType { get; set; }

        /// <summary>
        /// 奖励(积分额度,游戏次数,券ID)
        /// </summary>
        public string RewardValue { get; set; }

        /// <summary>
        /// 奖励名称
        /// </summary>
        public string RewardName { get; set; }

        /// <summary>
        /// 奖励是否成功
        /// </summary>
        public RewardResult Result { get; set; }

        /// <summary>
        /// 日志
        /// </summary>
        public string Message { get; set; }
    }
}
