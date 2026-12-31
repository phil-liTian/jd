using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Order
{
    /// <summary>
    /// 图形验证码响应
    /// </summary>
    public class CaptchResponse : ResponseModel<CaptchModel>
    {
    }

    public class CaptchModel
    {
        /// <summary>
        /// 图形验证码
        /// </summary>
        public string Captch { get; set; }
        /// <summary>
        /// 图形验证码Key
        /// </summary>
        public string CaptchKey { get; set; }
    }
}
