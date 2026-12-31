using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.Entity
{
    /// <summary>
    /// 猫管家发券系统配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CatCouponConfig : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        #region 增加长效二维码有效期

        /// <summary>
        /// 长效二维码
        /// </summary>
        public int LongDayQRCode { get; set; }

        #endregion 
        
    }
}
