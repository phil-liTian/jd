using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取寄语词库配置
    /// </summary>
   public  class CustomWishConfigModel
    {
        /// <summary>
        /// 寄语文案内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否是公共寄语
        /// </summary>
        public bool IsPublic { get; set; }
    }
}
