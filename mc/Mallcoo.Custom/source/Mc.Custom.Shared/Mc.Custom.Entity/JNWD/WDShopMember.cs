using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.JNWD
{
    /// <summary>
    /// 江宁万达商铺会员
    /// </summary>
    public class WDShopMember: LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 商户id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 商户logo
        /// </summary>
        public string ShopLogo { get; set; }
        /// <summary>
        /// 加入商铺会员时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime JoinTime { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public virtual bool IsDel { get; set; }
    }
}
