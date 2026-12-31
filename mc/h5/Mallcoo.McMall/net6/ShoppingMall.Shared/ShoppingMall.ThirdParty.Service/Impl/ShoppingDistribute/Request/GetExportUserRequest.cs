using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request
{
    /// <summary>
    /// 获取导入用户
    /// </summary>
    public class GetExportUserRequest:DistributeRequest
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
}
