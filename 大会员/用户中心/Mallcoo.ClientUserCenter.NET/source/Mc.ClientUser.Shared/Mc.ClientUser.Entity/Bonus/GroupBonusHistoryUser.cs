#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 集团会员积分变更历史，索引字段 MalID，UserID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupBonusHistoryUser : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///集团商场ID
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long? SubGroupID { get; set; }
        /// <summary>
        /// 会员池ID
        /// </summary>
        public long? BusinessPoolID { get; set; }
        /// <summary>
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 积分时间（产生积分业务的时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }
        /// <summary>
        /// 积分渠道(相应的动作的渠道枚举值)
        /// </summary>
        public int BonusChannel { get; set; }
        /// <summary>
        /// 积分渠道名称
        /// </summary>
        public string BonusChannelName { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public GroupBonusHistoryUser()
        {
            CreateTime = DateTime.Now;
        }
    }
}
