using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Response
{
    /// <summary>
    ///西瓜接口返回
    /// </summary>
    public class XiGuaResponse<T>
    {
        /// <summary>
        /// 描述信息
        /// 成功返回200
        /// 错误返回500
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 描述信息
        /// </summary>
        public string message { get; set; }

        /// <summary>
        ///  data
        /// </summary>
        public T data { get; set; }

        public bool isSuccess()
        {
            return code == "200";
        }
    }
}
