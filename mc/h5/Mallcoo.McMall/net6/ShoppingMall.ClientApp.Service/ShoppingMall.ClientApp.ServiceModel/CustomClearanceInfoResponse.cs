using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class CustomClearanceInfoResponse
    {
        public CustomClearanceInfoSModel CustomClearanceInfoSModel { get; set; }
    }

    public class CustomClearanceInfoSModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string IdentityName { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNo { get; set; }
    }
}
