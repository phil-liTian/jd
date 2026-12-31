using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 分类表
    /// </summary>
    [Table("category")]
    public class Category:SqlBasicEntity
    {
        /// <summary>
        /// 无参构造
        /// </summary>
        public Category()
        {
        }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 分类名称 限制50个字符
        /// </summary>
        [Column("name")]
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [Column("sort")]
        public int Sort { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Column("desc")]
        public string Desc { get; set; } = "";
    }
}
