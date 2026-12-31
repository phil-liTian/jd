using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductAddUpdateModel
    {
        public List<long> ProductCategoryMapList { get; set; }

        public Product Product { get; set; }

        public List<GuiGe> GuiGes { get; set; }

        public List<GuiGeData> GuiGeDatas { get; set; }

        public List<string> Photos { get; set; }

        public List<string> PhotoGuiges { get; set; }

        public string Content { get; set; }

        public string Video { get; set; }
        /// <summary>
        /// 分享封面图
        /// </summary>
        public string SharePhoto { get; set; }

        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareTitle { get; set; }

        /// <summary>
        /// 商品自提配置
        /// </summary>
        public ProductPickUpConfig PickUpConfig { get; set; }

        /// <summary>
        /// 是否限制自提 猫管家接口需要
        /// </summary>
        public bool IsLimitPickUp { get; set; }

        /// <summary>
        /// 商品拓展表
        /// </summary>
        public ProductExpand Expand { get; set; }

        /// <summary>
        /// 新分类id集合（餐饮分类）
        /// </summary>
        public List<long> CategoryIdList { get; set; }

        /// <summary>
        /// 渠道类型
        /// </summary>
        public DeliveryChannelType DeliveryChannelType { get; set; }

        public ProductAddUpdateModel()
        {
            this.ProductCategoryMapList = new List<long>();
            this.GuiGes = new List<GuiGe>();
            this.GuiGeDatas = new List<GuiGeData>();
            this.PhotoGuiges = new List<string>();
            this.Expand = new ProductExpand();
            this.CategoryIdList=new List<long>();
        }
    }
}
