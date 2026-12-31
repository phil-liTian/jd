using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 获取商品详情
    /// </summary>
    public class FuluGetProductDetailModel
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public int productId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string productName { get; set; }

        /// <summary>
        /// 商品类型：卡密、直充
        /// </summary>
        public string productType { get; set; }

        /// <summary>
        /// 面值
        /// </summary>
        public string faceValue { get; set; }

        /// <summary>
        /// 单价（单位：元）
        /// </summary>
        public string purchasePrice { get; set; }

        /// <summary>
        /// 销售状态：下架、上架、维护中、库存维护（商品列表显示的商品都是上架状态的商品）
        /// </summary>
        public string salesStatus { get; set; }

        /// <summary>
        /// 库存状态：断货、警报、充足（商品列表显示的商品都是非断货状态的商品，断货商品会自动下架）
        /// </summary>
        public string stockStatus { get; set; }

        /// <summary>
        /// 商品模板Id，可能为空
        /// </summary>
        public string templateId { get; set; }

        /// <summary>
        /// 商品详情（获取商品列表接口中商品详情信息不再维护，以获取商品信息接口中的商品详情为准）。
        /// </summary>
        public string details { get; set; }
    }


    public class DetailModel { 
    
        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductImage { get; set; }



    }
}
