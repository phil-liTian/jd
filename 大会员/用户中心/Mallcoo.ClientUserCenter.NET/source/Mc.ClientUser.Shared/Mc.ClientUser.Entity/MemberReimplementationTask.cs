using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    public enum MemberReimplementationOperation
    {
        WechatConfig = 1,
        WechatUsers = 2,
        Alipay = 3
    }

    public enum MemberReimplementationState
    {
        Pending = 0,
        Running = 1,
        Failed = 2,
        Completed = 3,
        CompletedWithErrors = 4,
        Cancelled = 5
    }

    [BsonIgnoreExtraElements]
    public class MemberReimplementationTask : IEntity<string>
    {
        [BsonId]
        public string ID { get; set; }
        public long MallID { get; set; }
        public string MallName { get; set; }
        public MemberReimplementationOperation Operation { get; set; }
        public MemberReimplementationState State { get; set; }
        public bool Active { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        public string Reason { get; set; }
        public DateTime CreateTimeUtc { get; set; }
        public DateTime UpdateTimeUtc { get; set; }
        public string LeaseToken { get; set; }
        public DateTime LeaseUntilUtc { get; set; }
        public int Phase { get; set; }
        public long[] UpperIDs { get; set; } = new long[3];
        public long[] EstimatedCounts { get; set; } = new long[3];
        public long[] CleanedCounts { get; set; } = new long[2];
        public long UserCursor { get; set; }
        public long UsersProcessed { get; set; }
        public long LogoutSucceeded { get; set; }
        public long LogoutFailed { get; set; }
        public long EmptyTokens { get; set; }
        public List<long> FailedUserSamples { get; set; } = new List<long>();
        public string LastError { get; set; }
        public List<MemberReimplementationAction> Actions { get; set; } = new List<MemberReimplementationAction>();
    }

    public class MemberReimplementationAction
    {
        public string Action { get; set; }
        public long OperatorID { get; set; }
        public string Operator { get; set; }
        public string Reason { get; set; }
        public DateTime TimeUtc { get; set; }
    }
}
