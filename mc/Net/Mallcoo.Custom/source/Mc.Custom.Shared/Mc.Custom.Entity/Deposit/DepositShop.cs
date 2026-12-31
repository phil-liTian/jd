using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    /// <summary>
    /// 储值卡商户二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DepositShop : LBaseMPEntity
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

    }
}
