using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetWxMiniAppWxaCodePathRequest : GetWxMiniAppWxaCodeRequest
    {
        /// <summary>
        /// 小程序跳转页面路径
        /// </summary>
        public string Path { get; set; }
    }
}
