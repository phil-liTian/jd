using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity._201704
{
    /// <summary>
    /// 2017年4月临时满赠用户领取记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserGetRecord_201704 : IEntity<string>
    {
        /// <summary>
        /// 用户领取记录ID
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 大POS盒子扫描积分记录ID
        /// </summary>
        public string PPRID { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        public DateTime GetTime { get; set; }
    }
}
