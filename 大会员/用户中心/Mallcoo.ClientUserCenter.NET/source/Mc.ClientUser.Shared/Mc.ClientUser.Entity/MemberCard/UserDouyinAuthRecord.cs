using System;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.MemberCard
{
    /// <summary>
    /// 用户抖音平台授权记录
    /// <para>同一用户在同一商场（由账号 + OpenID 反查的会员绑定确定）下只保留一条，由抖音用户自动积分授权状态通知按字段级更新维护。
    /// 每次通知（含重复、较早通知）都会向 UserDouyinAuthRecordHistory 追加一条快照用于追溯。</para>
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserDouyinAuthRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 构造函数，默认写入本地接收时间与正常状态
        /// </summary>
        public UserDouyinAuthRecord()
        {
            CreateTime = UpdateTime = DateTime.Now;
            this.Status = Status.Normal;
        }

        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团ID，取会员绑定的集团
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 项目ID，取会员绑定所在商场
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 猫酷用户ID，由通知 open_id + account_id 反查抖音会员绑定得到
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 抖音来客总部账户ID（通知 account_id）
        /// </summary>
        public string AccountID { get; set; }

        /// <summary>
        /// 用户会员池ID，取抖音会员卡配置 UserBusinessID
        /// </summary>
        public long UserBusinessID { get; set; }

        /// <summary>
        /// 关联平台用户标识（通知 open_id）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 平台授权类型，1 抖音无感积分
        /// </summary>
        public DouyinAuthType AuthType { get; set; }

        /// <summary>
        /// 授权状态：1已授权 2已取消
        /// </summary>
        public DouyinAuthStatus AuthStatus { get; set; }

        /// <summary>
        /// 授权变更时间（平台时间，取通知 change_time，用于授权流防乱序）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EventTime { get; set; }

        /// <summary>
        /// 事件发生原因文案
        /// </summary>
        public string EventReason { get; set; }

        /// <summary>
        /// 首次记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间，同时作为本系统通知接收时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }

    /// <summary>
    /// 用户抖音平台授权记录历史，字段与主记录一致，每次通知追加一条快照
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserDouyinAuthRecordHistory : UserDouyinAuthRecord
    {
    }
}
