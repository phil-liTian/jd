using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.SModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.BatchCustom
{
    /// <summary>
    /// 批量定制获取sku 回参
    /// </summary>
    public class GetSkuListResponse
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 批量下单门槛，单位：元，如6000元
        /// </summary>
        public decimal MinAmount { get; set; }


        /// <summary>
        ///CustomActivity ID
        /// </summary>
        public long CAID { get; set; }

        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// sku信息集合
        /// </summary>
        public List<SpecSModel> SpecSModelList { get; set; }



    }

    
}
