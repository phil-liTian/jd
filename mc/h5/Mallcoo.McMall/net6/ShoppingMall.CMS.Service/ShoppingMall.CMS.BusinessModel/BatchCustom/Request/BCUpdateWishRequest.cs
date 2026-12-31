using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 更新寄语相关
    /// </summary>
    public class BCUpdateWishRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 导入记录明细集合
        /// </summary>

        public List<long> IdList { get; set; }

        /// <summary>
        /// 类型 1 私定人姓名  2 寄语内容
        /// </summary>
        public ColorTypeEnum Type { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 字体
        /// </summary>
        public string Font { get; set; }

        /// <summary>
        /// 字体大小
        /// </summary>
        public string FontSize { get; set; }

        /// <summary>
        /// 水平位置
        /// </summary>
        public string TextAlign { get; set; }

        /// <summary>
        /// 垂直位置
        /// </summary>
        public string VerticalAlign { get; set; }
    }
}
