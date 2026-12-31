using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Model
{
    /// <summary>
    /// 抖音client token
    /// </summary>
    public class TiktokClientTokenModel
    {
        /// <summary>
        /// 接口调用的凭证
        /// 有效时间为 2 个小时
        /// 5 分钟内超过 500 次接口调用
        /// 有 5 分钟的缓冲时间，连续多次获取 client_token 只会保留最新的两个 client_token
        /// </summary>
        public string ClientToken { get; set; }
    }
}
