using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.SMS
{
    /// <summary>
    /// [发送短信接口]参数
    /// </summary>
    public class SendMsgParam
    {
        public string Mobile { get; set; }

        public string Content { get; set; }

    }
}
