using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取用户信息接口出参
    /// </summary>
    public class GetShoppingUserModel
    {
        /// <summary>
        /// 用户生日
        /// </summary>
        public DateTime? Birthday { get; set; }
    }
}
