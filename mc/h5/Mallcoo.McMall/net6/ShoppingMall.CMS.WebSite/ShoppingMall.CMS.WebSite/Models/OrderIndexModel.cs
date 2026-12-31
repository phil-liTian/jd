using Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Service.ContractModel;
using ShoppingMall.CMS.BusinessModel;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    ///  订单首页视图模型
    /// </summary>
    public class OrderIndexModel
    {
        /// <summary>
        ///  快递公司
        /// </summary>
        public List<ShoppingMall.Entity.ExpressCompany> ExpressCompanys { get; set; }

        /// <summary>
        /// 商铺
        /// </summary>
        public List<ShopInfoModel> Shops { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public List<MallInfoModel> Malls { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public List<ProductChannelModel> ProductChannels { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrderIndexModel()
        {
            this.ExpressCompanys = new List<Entity.ExpressCompany>();
            this.Shops = new List<ShopInfoModel>();
            ProductChannels = new List<ProductChannelModel>();
        }
    }
}