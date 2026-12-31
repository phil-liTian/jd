using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 秒杀活动商品关系表
    /// </summary>
    [Table("seckill_product")]
    public class SeckillProduct : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 秒杀活动ID
        /// </summary>
        [Column("seckill_id")]
        public long SeckillID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }

        /// <summary>
        /// 指向ProductSpec表的ID
        /// </summary>
        [Column("spec_id")]
        public long SpecID { get; set; }

        /// <summary>
        /// PropertyValueIds
        /// </summary>
        [Column("sku_id")]
        public string SkuID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }

    }
}
