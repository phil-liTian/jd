using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Request
{

    /// <summary>
    /// 根据猫酷用户ID取企微客户
    /// </summary>
    public class GetCorpCustomerByUserIdRequest: EnterpriceWXBaseRequest
    {

        /// <summary>
        /// 猫酷UserID
        /// </summary>
        public long McUserId { get; set; }

        /// <summary>
        /// 企业微信 userID
        /// </summary>
        public string QYWXUserId { get; set; }
    }
}
