using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Request
{
    /// <summary>
    /// 获取商场所有勋章 不分页
    /// </summary>
    public class GetMallMedalRequest : BaseRequest
    {
        /// <summary>
        /// 0/禁用，1启用，不传或者-1取全部状态
        /// </summary>
        public int status { get; set; }

        public GetMallMedalRequest()
        {
            status = 1;
        }
    }
}
