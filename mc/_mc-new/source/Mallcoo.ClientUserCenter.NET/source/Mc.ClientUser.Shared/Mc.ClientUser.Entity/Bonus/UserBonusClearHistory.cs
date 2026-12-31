using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.Bonus
{
    [BsonIgnoreExtraElements]
    public class UserBonusClearHistory : IEntity<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 积分清零规则ID
        /// </summary>
        public long BCID { get; set; }

        /// <summary>
        /// 清除的积分数
        /// </summary>
        public double ClearBonus { get; set; }
        
        /// <summary>
        /// 清零之前可用积分
        /// </summary>
        public double BeforeBonus { get; set; }

        /// <summary>
        /// 清零之后可用积分
        /// </summary>
        public double AfterBonus { get; set; }

        /// <summary>
        /// 清除时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ClearTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime createTime { get; set; }

        public UserBonusClearHistory()
        {
            createTime = DateTime.Now;
        }
    }
}
