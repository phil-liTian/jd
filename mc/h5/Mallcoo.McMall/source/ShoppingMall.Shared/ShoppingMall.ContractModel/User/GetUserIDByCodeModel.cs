using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.User
{
    /// <summary>
    ///  根据UserNo 获取用户ID
    /// </summary>
    public class GetUserIDByCodeModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }
}
