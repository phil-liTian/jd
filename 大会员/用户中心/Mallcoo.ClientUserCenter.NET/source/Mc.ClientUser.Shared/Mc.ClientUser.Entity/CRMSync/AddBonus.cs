using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CRMSync
{
    /// <summary>
    /// 加积分请求
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AddBonus : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public long Bonus { get; set; }
        /// <summary>
        /// 第三方CRM会员卡ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 同步状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 同步次数
        /// </summary>
        public int SyncTimes { get; set; }

        public AddBonus()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SyncState = Mc.ClientUser.Enum.SyncState.Processing;
        }

    }
}
