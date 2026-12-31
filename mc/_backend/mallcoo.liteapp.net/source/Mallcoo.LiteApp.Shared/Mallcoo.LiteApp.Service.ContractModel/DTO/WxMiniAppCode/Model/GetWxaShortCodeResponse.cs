using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 添加短码回调key
    /// </summary>
    public class GetWxaShortCodeResponse
    {
        /// <summary>
        ///新生成的链接，此链接可以被小程序识别
        /// </summary>
        public string NewUrl { get; set; }
        /// <summary>
        /// 短码唯一Key
        /// </summary>
        public string Base64Image { get; set; }
        /// <summary>
        /// oss的地址
        /// </summary>
        public string ImageUrl { get; set; }
    }
}
