using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class OcrRequest
    {
        public long MallId { get; set; }

        public string AppId { get; set; }

        /// <summary>
        /// 要检测的图片 url
        /// </summary>
        public string ImgUrl { get; set; }
    }
}
