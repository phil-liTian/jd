using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 获取用户基础信息
    /// </summary>
    public class GetUserInfoRequest:DistributeRequest
    {
        /// <summary>
        /// 用户手机号【与UserCode、UserId 三选一，优先级顺序UserId、Mobile、UserCode 】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 分销侧用户Code【与Mobile、UserId 三选一，优先级顺序UserId、Mobile、UserCode 】
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 用户UserID 【与Mobile、UserCode 三选一，优先级顺序UserId、Mobile、UserCode 】
        /// </summary>
        public long UserId { get; set; }
    }
}
