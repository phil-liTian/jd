using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商户配置信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopConfig : Repository.IEntity.IEntity<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 提货券有效期
        /// </summary>
        public int? CouponValidityDays { get; set; }

        /// <summary>
        /// 订单流水号前缀
        /// </summary>
        public string OrderNoPrefix { get; set; }



        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopConfig()
        {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
