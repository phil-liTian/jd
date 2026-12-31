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
    /// 属性值
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class ProductTypePropertyValueBasic : IAutoIncr<long>
    {
        /// <summary>
        /// 主键 数据上使用淘宝的Vid
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 属性名字
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 属性基本信息ID  使用淘宝PID
        /// </summary>
        public long PropertyID { get; set; }

        /// <summary>
        /// 所属类目的ID  使用淘宝CID
        /// </summary>
        public long ProductTypeBasicID { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductTypePropertyValueBasic()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
