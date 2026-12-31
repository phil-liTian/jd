using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取商品Sku信息以及规格信息
    /// </summary>
    public class ProductSkuDto
    {
        public string ProductName { get; set; }
        public string ShopName { get; set; }

        public List<SkuModel> SkuList { get; set; }
         
        public List<ProductPropertyValueDto> ProductProperty1 { get; set; }
        public List<ProductPropertyValueDto> ProductProperty2 { get; set; }

        public ProductSkuDto() {
            SkuList = new List<SkuModel>();
            ProductProperty1 = new List<ProductPropertyValueDto>();
            ProductProperty2 = new List<ProductPropertyValueDto>();
        }
    }

    public class SkuModel {

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }
        /// <summary>
        /// 需支付价
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 需支付积分
        /// </summary>
        public decimal Points { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }
        /// <summary>
        /// 规格Id
        /// </summary>
        public string PropertyValueIds { get; set; }
        /// <summary>
        /// 库存
        /// </summary>
        public long StoreCount { get; set; }

        public string Photo { get; set; }

    }

    public class ProductPropertyValueDto {

        /// <summary>
        /// ID
        /// </summary>	     
        public long ID { get; set; }

        /// <summary>
        /// 属性值名称
        /// </summary>
        public string Name { get; set; }
    }
}
