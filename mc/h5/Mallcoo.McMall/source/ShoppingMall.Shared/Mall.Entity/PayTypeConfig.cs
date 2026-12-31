using Mallcoo.Lib.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    /// <summary>
    /// 商场、商户支付方式配置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class PayTypeConfig : Repository.IEntity.IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 配置类型,1|商场，2|商家
        /// </summary>
        public PayConfigType ConfigType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        ///  商家名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 支付对象列表
        /// </summary>
        public List<PayTargetPayType> PayTargetPayTypeList { get; set; }

    }

    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PayTargetPayType
    {
        /// <summary>
        /// 支付对象
        /// </summary>
        public PayTarget PayTarget { get; set; }

        /// <summary>
        /// app支付方式列表
        /// </summary>
        public List<PayType> AppPayTypeList { get; set; }

        /// <summary>
        /// Web支付方式列表
        /// </summary>
        public List<PayType> WebPayTypeList { get; set; }
    }
}
