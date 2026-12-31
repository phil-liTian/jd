#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.Enum;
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
    /// 积分上限
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusLimit : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 每天总上限
        /// </summary>
        public double? TotalDay { get; set; }
        /// <summary>
        /// 每天个人总上限
        /// </summary>
        public double? TotalPerDay { get; set; }

        /// <summary>
        /// 积分类型
        /// </summary>
        public BonusAction BonusAction { get; set; }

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
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        /// <summary>
        /// 每天总上线（次数）
        /// </summary>
        public long? TotalDayLimit { get; set; }

        /// <summary>
        /// 每天个人总上线（次数）
        /// </summary>
        public long? TotalPerDayLimit { get; set; }

        /// <summary>
        /// 每月个人总上线（积分）
        /// </summary>
        public long? TotalPerMonth { get; set; }

        /// <summary>
        /// 每月个人总上线（次数）
        /// </summary>
        public long? TotalPerMonthLimit { get; set; }

        public BonusLimit()
        {
            Status = Status.Normal;
        }
    }
}
