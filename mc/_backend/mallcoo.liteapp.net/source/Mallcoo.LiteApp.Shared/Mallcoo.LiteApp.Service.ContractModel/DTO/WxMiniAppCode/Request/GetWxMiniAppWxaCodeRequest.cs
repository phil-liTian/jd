using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class GetWxMiniAppWxaCodeRequest : GetWxMiniAppWxaCodeRequestBase
    {
        /// <summary>
        /// 微信小程序Id
        /// </summary>
        public string MiniAppId { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

    }
}
