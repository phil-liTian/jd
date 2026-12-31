using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 抖音配置相关
    /// </summary>
    public class TiktokConfigModel
    {

        /// <summary>
        /// 直播抖音号
        /// </summary>
        public string TiktokNo { get; set; }

        /// <summary>
        /// 客服抖音号
        /// </summary>
        public string KfTiktokNo { get; set; }
    }
}
