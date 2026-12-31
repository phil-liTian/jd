using Mc.Custom.Enum.DYC;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Custom.Entity.DYC
{
    public class ActivityCompleted : LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 活动id
        /// </summary>
        [SubDisplayName("活动id", 1)]
        public long ActivityId { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        [SubDisplayName("活动名称", 2)]
        public string ActivityName { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("会员卡号", 3)]
        public string SubCardNo
        {
            get
            {
                return CardNo;
            }
        }
        /// <summary>
        /// 手机号
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("手机号", 4)]
        public string SubMobile
        {
            get
            {
                return Mobile;
            }
        }

        /// <summary>
        /// 活动完成状态
        /// </summary>
        public Mc.Custom.Enum.DYC.TaskStatus ActivityCompletedStatus { get; set; }

        /// <summary>
        /// 活动完成状态
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("活动完成状态", 5)]
        public string txtActivityCompletedStatus
        {
            get
            {
                return ActivityCompletedStatus.Description();
            }
        }
        /// <summary>
        /// 是否已领取券奖励
        /// </summary>
        public bool IsReceiveCoupon { get; set; }
        /// <summary>
        /// 是否领取积分奖励
        /// </summary>
        public bool IsReceivePoint { get; set; }
        /// <summary>
        /// 是否领取抽奖机会奖励
        /// </summary>
        public bool IsReceiveGame { get; set; }
        /// <summary>
        /// 是否领取团购奖励
        /// </summary>
        public bool IsReceiveTuan { get; set; }
        /// <summary>
        /// 是否领取全部奖励
        /// </summary>
        public bool IsReceive { get; set; }
        /// <summary>
        /// 是否第一次领取
        /// </summary>
        public bool FirstReceive { get; set; } = true;
        /// <summary>
        /// 是否已领取奖励
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("是否已领取奖励", 6)]
        public string txtIsReceive
        {
            get
            {
                return IsReceive ? "是" : "否";
            }
        }
        /// <summary>
        /// 领取方式
        /// </summary>
        public Access CollectionMethod { get; set; }
        /// <summary>
        /// 活动完成状态
        /// </summary>
        [BsonIgnore]
        [SubDisplayName("领取方式", 7)]
        public string txtCollectionMethod
        {
            get
            {
                return CollectionMethod.Description();
            }
        }
    }
}
