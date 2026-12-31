using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.Curve
{
    /// <summary>
    /// 商品销量记录明细
    /// </summary>
    [Table("product_sale_detail")]
    public class ProductSaleDetail : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [Column("id")]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        [Column("mall_id")]
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        [Column("shop_id")]
        public long ShopID { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        [Column("product_id")]
        public long ProductID { get; set; }

        /// <summary>
        /// 目标ID  sale_type=1 订单明细ID  2 退单明细ID 3 寄送单id
        /// </summary>
        [Column("target_id")]
        public long TargetId { get; set; }

        /// <summary>
        /// 销售类型 1 下单新增 |  2 退款减少 | 3 寄送
        /// </summary>
        [Column("sale_type")]
        public SaleType SaleType { get; set; }

        /// <summary>
        /// 订单类型 1-物流订单 | 2-寄存订单 | 3-寄送单
        /// </summary>
        [Column("order_type")]
        public int OrderType { get; set; }

        /// <summary>
        /// sku id
        /// </summary>
        [Column("sku_id")]
        public string SkuID { get; set; }

        /// <summary>
        /// 批次号 
        /// </summary>
        [Column("batch")]
        public string Batch { get; set; }   
        
        /// <summary>
        /// 批次号 
        /// </summary>
        [Column("bar_code")]
        public string BarCode { get; set; }

        /// <summary>
        /// 日期字符串(年月日)
        /// </summary>
        [Column("date_str")]
        public string DateStr { get; set; }


        /// <summary>
        /// 是否删除 是否删除 0 未删除 1 删除
        /// </summary>
        [Column("is_delete")]
        public bool IsDelete { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Column("create_time")]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [Column("update_time")]
        public DateTime UpdateTime { get; set; }

        public ProductSaleDetail()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public ProductSaleDetail(long mallID, long shopID, long productID, long targetId, SaleType saleType, int orderType, string skuID, string barCode, string dateStr)
        {
            MallID = mallID;
            ShopID = shopID;
            ProductID = productID;
            TargetId = targetId;
            SaleType = saleType;
            OrderType = orderType;
            SkuID = skuID;
            BarCode = barCode;
            DateStr = dateStr;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
