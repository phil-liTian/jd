using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CommonModel
{
    /// <summary>
    /// 商户信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopInfo
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 自定义编号
        /// </summary>
        public string ShopCode { get; set; }
    }
}
