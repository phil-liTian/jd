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
    public class SendVCodeParam
    {
        public string Mobile { get; set; }
        /// <summary>
        /// 短信验证码类型
        /// </summary>
        public Enum.SMSType SMSType { get; set; }
    }
}
