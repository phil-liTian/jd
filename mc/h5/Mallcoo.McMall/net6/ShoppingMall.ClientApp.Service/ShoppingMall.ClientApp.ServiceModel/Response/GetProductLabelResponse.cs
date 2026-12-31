using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    /// <summary>
    /// 获取商品标签接口 出参
    /// </summary>
    public class GetProductLabelModel
    {
        /// <summary>
        /// 商品Id
        /// </summary>
        public long ProductId { get; set; }

        /// <summary>
        /// 标签图标路径
        /// </summary>
        public string LabelUrl { get; set; }
    }
}
