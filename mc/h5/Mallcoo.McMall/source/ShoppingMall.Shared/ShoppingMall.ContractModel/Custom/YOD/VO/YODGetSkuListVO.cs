using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.Custom.YOD.VO
{
    /// <summary>
    /// 获取sku级别的分页
    /// </summary>
    public class YODGetSkuListVO
    {
        
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<ProductSkuVO> Products {get; set; }

        /// <summary>
        /// 商品总数量
        /// </summary>
        public int Total { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public YODGetSkuListVO() {
            Products = new List<ProductSkuVO>();
        }
    }

    /// <summary>
    /// 商品sku级别实体
    /// </summary>
    public class ProductSkuVO
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品Name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片url
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 规格销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 商品属性值Ids(skuid)
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 商品库
        /// </summary>
        public int ProductSource { get; set; }

        /// <summary>
        /// 商品参与活动类型 1 私定 2 创世版
        /// </summary>
        public int ActType { get; set; }

        /// <summary>
        /// 税率
        /// </summary>
        public decimal Tax { get; set; }

        /// <summary>
        /// 商品分类编码
        /// </summary>
        public string TaxCategoryCode { get; set; }

        /// <summary>
        /// 商品编码 如果不存在，则使用ProductSpecCode
        /// </summary>
        public string TaxProductCode { get; set; }

        /// <summary>
        /// 是否不开票 true 表示不开票 false 表示开票
        /// </summary>
        public bool BanTax { get; set; }

    }
}
