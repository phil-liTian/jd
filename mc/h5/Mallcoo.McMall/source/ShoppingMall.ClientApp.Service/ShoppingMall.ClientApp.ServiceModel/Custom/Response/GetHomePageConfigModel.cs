using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取用户当前最早寄存时间 接口出参
    /// </summary>
    public class GetHomePageConfigModel
    {
        /// <summary>
        /// 前最早寄存时间
        /// </summary>
        public DateTime? EarliestDate { get; set; }

        /// <summary>
        /// 当前定制商品客服电话
        /// </summary>
        public string ServiceMobile { get; set; }
    }
}
