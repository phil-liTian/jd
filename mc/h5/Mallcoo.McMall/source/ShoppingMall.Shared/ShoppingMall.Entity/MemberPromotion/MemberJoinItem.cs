using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 勋章参与商品或者商户
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberJoinItem
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品SkuId
        /// </summary>
        public string SkuId { get; set; }

    }
}
