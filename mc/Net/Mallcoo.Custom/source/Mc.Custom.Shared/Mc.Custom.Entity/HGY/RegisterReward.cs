
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.Enum.YDYun;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HGY
{
    /// <summary>
    /// 开卡注册奖励配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class RegisterReward : IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        public string Name { get; set; }


        public string No { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Description { get; set; }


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
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 注册类别
        /// </summary>
        public long TypeID { get; set; }

        /// <summary>
        /// 注册类别名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 是否赠送积分
        /// </summary>
        public bool IsSendBonus { get; set; }

        /// <summary>
        /// 赠送积分数
        /// </summary>
        public double SendBonus { get; set; }

        /// <summary>
        /// 是否赠送券
        /// </summary>
        public bool IsSendCoupon { get; set; }

        /// <summary>
        /// 送券
        /// </summary>
        public VoucherCoupon SendCoupon { get; set; }

        /// <summary>
        /// 是否增送游戏机会
        /// </summary>
        public bool IsSendGames { get; set; }

        public GameTimes SendGames { get; set; }

        /// <summary>
        /// 是否享有特定的卡等级
        /// </summary>
        public bool IsInitCardType { get; set; }

        public ComItem MallcardType { get; set; }

        /// <summary>
        /// 是否打标签
        /// </summary>
        public bool IsHasTags { get; set; }
        public List<ComItem> Tags { get; set; }
    }

    public class ComItem
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
}
