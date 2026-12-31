using Mall.Enum;
using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 商场会员
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCard : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡号id (会员编号)
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 会员积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 会员手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? MallGroupID { get; set; }

        /// <summary>
        /// 异步开卡状态
        /// </summary>
        [BsonIgnore]
        public SyncState SyncState { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }
    }
}
