using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
   public class QRCodeJumpDeleteRequest:BaseRequest
    {
        /// <summary>
        /// 二维码规则
        /// </summary>
        public String prefix { get; set; }
    }
}
