using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ThirdService.ContractModel
{
    public class WecloudxRequest
    {
        /// <summary>
        /// 请求id，用于跟踪
        /// </summary>
        public string request_id { get; set; }

        /// <summary>
        /// 加密数据
        /// </summary>
        public string encrypt_data { get; set; }
    }
}
