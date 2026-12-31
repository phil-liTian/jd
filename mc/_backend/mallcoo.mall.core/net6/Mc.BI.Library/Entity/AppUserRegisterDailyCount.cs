using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Entity
{
    /// <summary>
    /// 用户数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppUserRegisterDailyCount:BaseEntity
    {
        /// <summary>
        /// 净关注用户数(新)
        /// </summary>
        public int? WXCount { get; set; }

        /// <summary>
        /// 净关注用户数(旧)
        /// </summary>
        public int NetFollowCount { get; set; }

        /// <summary>
        /// 新增粉丝数
        /// </summary>
        public int? FollowCount { get; set; }

        /// <summary>
        /// Type
        /// </summary>
        public int Type { get; set; }
    }
}
