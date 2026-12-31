using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品与分类关系
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ProductCategoryMap : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户端商品分类ID List
        /// </summary>
        public List<long> CustomerCategoryIDList { get; set; }

        /// <summary>
        /// 对应关系来源
        /// </summary>
        public Enum.ProductSource ProductSource { get; set; }

        /// <summary>
        /// 关联主键ID【有值时，表示从公共库同步过来】
        /// </summary>
        public long LinkedID { get; set; }

        /// <summary>
        /// 是否在分类的商品列表中显示此商品（true：显示，false：隐藏）
        /// </summary>
        public bool IsDisplayOnList { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTIme { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ProductCategoryMap()
        {
            CreateTIme = DateTime.Now;
        }
    }
}
