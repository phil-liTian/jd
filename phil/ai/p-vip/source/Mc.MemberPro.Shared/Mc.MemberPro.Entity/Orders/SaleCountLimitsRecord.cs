using Mc.Mall.Enum;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 限购次数记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SaleCountLimitsRecord : BaseMallEntity
    {

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SpecID { get; set; }
        
        /// <summary>
        /// 用户ID / 下单人ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int Count { get; set; }


        public SaleCountLimitsRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
