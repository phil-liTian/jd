using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity.Task
{
    /// <summary>
    /// 微信小白盒入会有礼积分发放成功归档表（仅成功；失败仍留在 WxWhiteBoxJoinRewardPendingTask）
    /// MongoDB 索引规划（需运维手工创建）：
    /// 1. ix_taskid：{ TaskID:1 }  追溯原 PendingTask.ID
    /// 2. ux_dedup unique：{ GroupID:1, UserBusinessID:1, Mobile:1, ActivityID:1 }
    ///    授权落表前 Exists 判重，防止成功归档后重复 Insert Pending
    /// 3. ix_createtime：{ CreateTime:1 }  按时间排查
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxWhiteBoxJoinRewardPendingTaskLog : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 原 PendingTask.ID
        /// </summary>
        public long TaskID { get; set; }

        public long GroupID { get; set; }

        public long UserBusinessID { get; set; }

        public long MallID { get; set; }

        public string MiniOpenID { get; set; }

        public string WxCode { get; set; }

        public string MemberCardTemplateID { get; set; }

        public string Mobile { get; set; }

        public long UserID { get; set; }

        public string ActivityID { get; set; }

        public int RewardPoints { get; set; }

        public ProcessState ProcessState { get; set; }

        public int RunNumber { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RunTime { get; set; }

        /// <summary>
        /// 原任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TaskCreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public WxWhiteBoxJoinRewardPendingTaskLog()
        {
            ProcessState = ProcessState.Success;
            CreateTime = DateTime.Now;
        }
    }
}
