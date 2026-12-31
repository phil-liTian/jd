using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 获取client_token 参数
    /// </summary>
    public class GetTiktokClientTokenRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 抖音小程序AppID
        /// </summary>
        public string AppID { get; set; }
    }
}
