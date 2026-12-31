
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    public class RelishSModel
    {
        /// <summary>
        /// 商品属性值Id  product_property_value表ID
        /// </summary>
        public long PropertyValueID { get; set; }

        /// <summary>
        /// 商品属性值名称 product_property_value表name
        /// </summary>
        public string PropertyValueName { get; set; }

        /// <summary>
        /// 口感
        /// </summary>
        public string Flavor { get; set; }

        /// <summary>
        /// 风味简介
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 风味示意图
        /// </summary>
        public string Photo { get; set; }


        /// <summary>
        /// 可用库存
        /// </summary>
        public bool ShowSellOut { get; set; }
    }
}
