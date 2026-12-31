using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.LaXin
{

    /// <summary>
    /// 员工分享官拉新活动参与记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StaffLaXinActItem : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 参与用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 参与用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 参与用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 参与时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ParticipationTime { get; set; }

        /// <summary>
        /// 是否已领取
        /// </summary>
        public bool IsReceived { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime? ReceivedTime { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public StaffLaXinActItem()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
}
