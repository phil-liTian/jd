using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CityMembership
{
    /// <summary>
    /// 城市会员权益 领取记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CityMemberRightAcquireLog : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 奖励类型
        /// </summary>
        public RewardType Type { get; set; }

        /// <summary>
        /// 奖励状态
        /// </summary>
        public RewardStatus RewardStatus { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 城市会员权益编号
        /// </summary>
        public string MembershipRightNo { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 领取人ID
        /// </summary>
        public long AcquireUID { get; set; }

        /// <summary>
        /// 领取人手机号
        /// </summary>
        //public string AcquireMobile { get; set; }

        /// <summary>
        /// 记录日志
        /// </summary>
        public List<RewardLog> RewardLogList { get; set; }

    }

    public class RewardLog
    {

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

}
