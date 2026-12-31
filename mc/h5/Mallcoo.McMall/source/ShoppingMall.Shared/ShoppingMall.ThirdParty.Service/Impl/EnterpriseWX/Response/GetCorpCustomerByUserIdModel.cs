using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Response
{
    /// <summary>
    /// 根据猫酷用户ID取企微客户
    /// </summary>
    public class GetCorpCustomerByUserIdModel
    {
        /// <summary>
        /// 服务商主体下的外部联系人UserID
        /// </summary>
        public string ExternalUserId { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long McUserId { get;set; }

        public List<FollowUserModel> FollowUsers { get; set; }
    }

    public class FollowUserModel
    {

        /// <summary>
        /// 企微客户联系人ID
        /// </summary>
        public string UserId { get; set;}
    }
}
