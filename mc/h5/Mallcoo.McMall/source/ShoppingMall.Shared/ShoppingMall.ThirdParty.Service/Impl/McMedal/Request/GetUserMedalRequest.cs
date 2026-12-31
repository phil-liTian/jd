using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Request
{
    /// <summary>
    /// 获取用户勋章接口入参
    /// </summary>
    public class GetUserMedalRequest: BaseRequest
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public long userID { get; set; }
    }
}
