using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.ClientUser.Entity.Task
{
    /// <summary>
    /// 微信小白盒拉新入会有礼积分待发放任务表
    /// 字段结构参考 WxMemberUserSNSInfo，判重键：GroupID + UserBusinessID + Mobile + ActivityID
    /// 成功发放后归档到 WxWhiteBoxJoinRewardPendingTaskLog 并从本表删除；失败记录留在本表排查/重激活。
    /// MongoDB 索引规划（需运维手工创建，集合名与实体一致）：
    /// 1. ux_dedup unique：{ GroupID:1, UserBusinessID:1, Mobile:1, ActivityID:1, Status:1 }
    ///    授权落表判重；同一 Normal 任务只允许一条
    /// 2. ix_bind_userid：{ GroupID:1, UserBusinessID:1, Mobile:1, UserID:1, Status:1 }
    ///    SNS 绑 UserID 时批量回填 UserID=0
    /// 3. ix_enqueue：{ ProcessState:1, Status:1, IsLocked:1, UserID:1, CreateTime:1 }
    ///    TSP Enqueue：NotProcess + Normal + 未锁定 + UserID&gt;0 + CreateTime 延迟
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxWhiteBoxJoinRewardPendingTask : IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }

        public long GroupID { get; set; }

        public long UserBusinessID { get; set; }

        public long MallID { get; set; }

        public string MiniOpenID { get; set; }

        public string WxCode { get; set; }

        public string MemberCardTemplateID { get; set; }

        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID（开卡/绑卡后回填，初始为0）
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 入会有礼活动ID
        /// </summary>
        public string ActivityID { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardPoints { get; set; }

        public ProcessState ProcessState { get; set; }

        public string ErrMessage { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RunTime { get; set; }

        public int RunNumber { get; set; }

        public bool IsLocked { get; set; }

        public Status Status { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public WxWhiteBoxJoinRewardPendingTask()
        {
            ProcessState = ProcessState.NotProcess;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
