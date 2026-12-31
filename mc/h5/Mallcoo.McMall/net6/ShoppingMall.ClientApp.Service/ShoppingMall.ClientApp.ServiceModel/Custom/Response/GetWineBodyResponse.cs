using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Request
{
    /// <summary>
    /// 获取酒体回参
    /// </summary>
    public class GetWineBodyResponse
    {
        /// <summary>
        ///CustomActivity ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 酒体头图
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 酒体信息集合
        /// </summary>
        public List<WineBodySModel> WineBodyList { get; set; }

        /// <summary>
        /// 商品折扣信息
        /// </summary>
        public ProductDiscountRateModel ProductDiscountRateModel { get; set; }

        /// <summary>
        /// 售后服务政策说明
        /// </summary>
        public string AfterSalePolicy { get; set; }

        /// <summary>
        /// 批次号说明
        /// </summary>
        public string BatchDesc { get; set; }
    }

    
}
