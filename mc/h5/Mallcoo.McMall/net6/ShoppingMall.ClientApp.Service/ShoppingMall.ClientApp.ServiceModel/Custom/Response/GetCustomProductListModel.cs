using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 酉无忌商品列表
    /// </summary>
    public class GetCustomProductListModel
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 酒标logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string Relich { get; set; }

        /// <summary>
        /// 商品SkuID
        /// </summary>
        public string SkuID { get; set; }


        /// <summary>
        /// 商品sku名称
        /// </summary>
        public string SkuName { get; set; }

        /// <summary>
        ///度数
        /// </summary>
        public string Degree { get; set; }

        /// <summary>
        /// 容量
        /// </summary>
        public string Capacity { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public int ActType { get; set; }

        public GetCustomProductListModel()
        {
            Degree = "52度";
            Capacity = "500ml";
        }
    }
}
