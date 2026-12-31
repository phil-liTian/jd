using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetMallWxMiniAppWxaCodeRequest : GetWxMiniAppWxaCodeRequestBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
