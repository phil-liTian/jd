using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Model
{

    /// <summary>
    /// 获取商品详情接口出参
    /// </summary>
    public class GetProductDetailModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 商品sku属性值
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 商品sku属性值Id
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品sku编码
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 商品SKU图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        ///商品SKU划线价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 商品SKU销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 商品SKU需支付金额
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 商品SKU需支付积分
        /// </summary>
        public decimal Bonus { get; set; }

        /// <summary>
        /// 是否含有库存（商品总库存）
        /// </summary>
        public bool HaveStock { get; set; }

        /// <summary>
        /// 商品简介
        /// </summary>
        public string Desc { get; set; }
    }
}
