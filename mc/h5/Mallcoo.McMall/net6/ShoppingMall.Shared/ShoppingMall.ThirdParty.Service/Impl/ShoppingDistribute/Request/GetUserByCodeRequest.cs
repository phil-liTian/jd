using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 根据UserCode 获取用户信息
    /// </summary>
    public class GetUserByCodeRequest : DistributeRequest
    {
        /// <summary>
        /// 分销用户编码
        /// </summary>
        public string UserCode { get; set; }
    }
}
