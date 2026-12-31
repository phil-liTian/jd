using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK.Request
{
    /// <summary>
    /// 单号智能识别
    /// </summary>
    public class AutoNumberRequest: BaseRequest,IRequest
    {
        /// <summary>
        /// 单号
        /// </summary>
        public string num { get; set; }


        public string GetUrl(string baseUrl) {
            return baseUrl + "autonumber/auto";
        }
    }
}
