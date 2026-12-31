using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Request
{
    public class GetMallWxMiniAppVersionListRequest
    {
        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }
    }
}
