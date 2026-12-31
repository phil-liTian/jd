using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{
    /// <summary>
    /// 万达协议响应报文
    /// </summary>
    public class WDAgreementResponse
    {
        /// <summary>
        /// 协议标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }
    }
}
