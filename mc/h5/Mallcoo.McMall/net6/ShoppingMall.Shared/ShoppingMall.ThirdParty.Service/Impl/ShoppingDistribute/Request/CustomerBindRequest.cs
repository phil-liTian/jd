using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 绑定客户
    /// </summary>
    public class CustomerBindRequest: DistributeRequest
    {
        /// <summary>
        /// 电商C端用户ID
        /// </summary>
        public long CustomerID { get; set; }

        /// <summary>
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 分享人UID (与UserCode 二选一)
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 是否查找关系绑定
        /// </summary>
        public bool BindParent { get; set; }
    }
}
