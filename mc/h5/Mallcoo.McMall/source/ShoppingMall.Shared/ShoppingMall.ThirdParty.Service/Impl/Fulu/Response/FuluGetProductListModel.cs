using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 获取商品列表
    /// </summary>
    public class FuluGetProductListModel
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long productId { get; set; }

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
        /// 销售状态：下架、上架、维护中、库存维护
        /// </summary>
        public string salesStatus { get; set; }

        /// <summary>
        /// 库存状态：断货、警报、充足
        /// </summary>
        public string stockStatus { get; set; }

        /// <summary>
        /// 商品模板Id，可能为空
        /// </summary>
        public string templateId { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public string details { get; set; } 
    }
}
