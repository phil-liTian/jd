using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Fulu
{
    /// <summary>
    /// 获取福禄商品
    /// </summary>
    public class GetFuluProductListModel
    {
        /// <summary>
        /// 商品编号
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品类型：卡密、直充
        /// </summary>
        public string ProductType { get; set; }

        /// <summary>
        /// 面值
        /// </summary>
        public string FaceValue { get; set; }

        /// <summary>
        /// 单价（单位：元）
        /// </summary>
        public string PurchasePrice { get; set; }

        /// <summary>
        /// 销售状态：下架、上架、维护中、库存维护
        /// </summary>
        public string SalesStatus { get; set; }

        /// <summary>
        /// 库存状态：断货、警报、充足
        /// </summary>
        public string StockStatus { get; set; }

        /// <summary>
        /// 商品模板Id，可能为空
        /// </summary>
        public string TemplateId { get; set; }

        /// <summary>
        /// 是否已导入
        /// </summary>
        public bool IsImported { get; set; }
    }
}
