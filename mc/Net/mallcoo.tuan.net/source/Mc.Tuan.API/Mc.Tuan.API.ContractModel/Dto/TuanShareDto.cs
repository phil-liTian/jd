using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    public class TuanShareDto
    {
        /// <summary>
        /// 图片地址
        /// </summary>
        public string SharePicture { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string ShareTitle { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        public string ShareContent { get; set; }
    }
}
