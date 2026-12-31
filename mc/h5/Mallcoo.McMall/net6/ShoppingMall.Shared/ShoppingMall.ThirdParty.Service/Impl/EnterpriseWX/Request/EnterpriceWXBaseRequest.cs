using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request
{
    /// <summary>
    /// 企业微信接口 入参基类
    /// </summary>
    public class EnterpriceWXBaseRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
