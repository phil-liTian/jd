using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品品类属性值
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class ProductTypePropertyValue : IEntity<long>
    {
        /// <summary>
        /// 主键 数据上使用淘宝的
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 属性名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 属性基本信息ID
        /// </summary>
        public long PropertyID { get; set; }

        /// <summary>
        /// 所属类目的ID  使用淘宝CID
        /// </summary>
        public long ProductTypeID { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductTypePropertyValue()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
