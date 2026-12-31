using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 商品分类关系表
    /// </summary>
    [Table("product_category")]
    public class ProductCategory : Repository.IEntity.IAutoIncr<long>
    {

        /// <summary>
        /// 无参构造
        /// </summary>
        public ProductCategory()
        {

        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="categoryID"></param>
        /// <param name="creatorID"></param>
        /// <param name="creator"></param>
        public ProductCategory(long productID, long categoryID, long creatorID, string creator)
            : this()
        {
            ProductID = productID;
            CategoryID = categoryID;
            CreatorID = creatorID;
            Creator = creator;
        }



        /// <summary>
        /// 主键ID
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }

        /// <summary>
        /// 分类ID
        /// </summary>
        [Column("category_id")]
        public long CategoryID { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        [Column("creator_id")]
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        [Column("creator")]
        public string Creator { get; set; }

    }
}
