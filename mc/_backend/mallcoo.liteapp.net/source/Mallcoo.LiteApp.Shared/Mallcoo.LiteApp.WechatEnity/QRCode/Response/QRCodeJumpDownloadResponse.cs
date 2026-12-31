using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
   public class QRCodeJumpDownloadResponse:BaseResponse
    {
        /// <summary>
        /// 文件名称
        /// </summary>
        public string file_name { get; set; }

        /// <summary>
        /// 文件内容
        /// </summary>
        public string file_content { get; set; }
        
    }
}
