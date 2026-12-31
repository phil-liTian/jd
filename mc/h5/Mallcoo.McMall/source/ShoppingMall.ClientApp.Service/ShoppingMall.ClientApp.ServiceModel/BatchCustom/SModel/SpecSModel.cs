
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.SModel
{
    public class SpecSModel
    {
        /// <summary>
        /// 规格ID
        /// </summary>
        public long SpecID { get; set; }
        /// <summary>
        /// 属性Ids | 2,3
        /// </summary>
        public string PropertyIds { get; set; }

        /// <summary>
        /// 属性名称 | 颜色,尺码
        /// </summary>
        public string PropertyNames { get; set; }

        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 属性1名称
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }


        /// <summary>
        /// sku所属属性的图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 实卖价
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        /// <summary>
        /// 抵扣积分
        /// </summary>
        public decimal? Points { get; set; }

        /// <summary>
        /// 当前库存
        /// </summary>
        public long CurrentStock { get; set; }
    }
}
