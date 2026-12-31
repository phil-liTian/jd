using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    public class GetVCodeRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 图片验证码宽度，可省略
        /// </summary>
        public int Width { get; set; } = 80;


        /// <summary>
        /// 图片验证码高度，可省略
        /// </summary>
        public int Height { get; set; } = 30;

    }
}
