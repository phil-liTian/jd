using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class UpdateMemberPrivilegeStyleRequest
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 样式图片链接地址
        /// </summary>
        public string StyleImageUrl { get; set; }

        /// <summary>
        /// 背景图片链接地址
        /// </summary>
        public string BgImageUrl { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public string BgColor { get; set; }

        /// <summary>
        /// 分隔图片链接地址
        /// </summary>
        public string SeparateImageUrl { get; set; }
    }
}
