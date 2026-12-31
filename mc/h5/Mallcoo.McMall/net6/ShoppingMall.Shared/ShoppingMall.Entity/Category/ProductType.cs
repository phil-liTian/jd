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
    ///商场 商品品类
    /// </summary>
    [BsonIgnoreExtraElements]
    [Obsolete]
    public class ProductType : IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 商品品类主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否有下级节点
        /// </summary>
        public bool IsParent { get; set; }

        /// <summary>
        /// 商品类目名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// ProductTypeBasic.ID
        /// </summary>
        public long PositionTypeBasicID { get; set; }

        /// <summary>
        /// 上级商品类目编号 第一级 ParentID=0
        /// </summary>
        public long ParentPositionTypeBasicID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductType()
        {
            Status = Mc.Mall.Enum.Status.Normal;
        }
    }
}
