using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.User
{
    /// <summary>
    /// 根据UserNo 获取用户ID
    /// </summary>
    public class GetUserIDByCodeRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户Code
        /// </summary>
        public string UserCode { get; set; }
    }
}
