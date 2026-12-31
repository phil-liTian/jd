using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Label;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class ShopProducIndexModel
    {
        public List<CustomerCategory> CustomerCategorys { get; set; }

        public List<DeliverTemplate> DeliverTemplates { get; set; }

        public ProductOneDomain ProductOneDomain { get; set; }

        public MallConfig MallConfig { get; set; }

        public ShopShowListModel ShopShowConfig { get; set; }

        public List<ProductChannelModel> ProductChannels { get; set; }

        public string ShopCode { get; set; }

        /// <summary>
        /// 是否从公共商品库导入商品 0 false 1 true
        /// </summary>
        public int IsImport { get; set; }

        /// <summary>
        /// 商品服务标签
        /// </summary>
        public List<LabelModel> Labels { get; set; }

        /// <summary>
        /// 是否强制开启商品服务标签开关（true：是，false：否）
        /// </summary>
        public bool LabelForceOn { get; set; }

        public ShopProducIndexModel()
        {
            this.CustomerCategorys = new List<CustomerCategory>();
            this.DeliverTemplates = new List<DeliverTemplate>();
            this.ProductChannels = new List<ProductChannelModel>();
            this.Labels=new List<LabelModel>();
        }
    }
}