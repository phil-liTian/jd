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

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 勋章
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Medal : IAutoIncr<long>
    {
        /// <summary>
        /// 勋章ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 勋章名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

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
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        /// 所属模块
        /// </summary>
        public Module Module { get; set; } = Module.YDYun;

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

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
        /// 徽章类别
        /// </summary>
        public MedalType MedalType { get; set; }

        /// <summary>
        /// 数 量
        /// </summary>
        public int Count { get; set; }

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
    }

    public class VoucherCoupon
    {
        public int ID { get; set; }
        public string VoucherTypeName { get; set; }
        public int VoucherType { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherRealID { get; set; }
        public string VorcherName { get; set; }
        public string EffectiveTips { get; set; }
        public int EffectiveDays { get; set; }
        public int StoreCount { get; set; }
        public int AvailableCount { get; set; }
        public int Count { get; set; }
        public int CountPerPerson { get; set; }
        public string Provider { get; set; }
        public bool IsVerification { get; set; }
    }

    public class GameTimes
    {
        /// <summary>
        /// 游戏ID
        /// </summary>
        public string GameID { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 游戏URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 增送游戏次数
        /// </summary>
        public string Times { get; set; }
    }
}
