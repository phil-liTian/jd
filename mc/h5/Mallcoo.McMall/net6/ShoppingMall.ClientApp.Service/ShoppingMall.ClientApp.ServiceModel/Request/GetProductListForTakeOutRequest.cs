using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Request
{
    /// <summary>
    /// 获取分类下的商品（外卖项目）
    /// </summary>
    public class GetProductListForTakeOutRequest: GetTakeOutRequest
    {
        /// <summary>
        /// 分类ID 为0表示获取所有
        /// </summary>
        public long CategoryID { get; set; }

    }
}
