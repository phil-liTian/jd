using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取公共寄语列表入参
    /// </summary>
    public class PubWishGetListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 寄语类型 1 公共寄语 2 主题寄语 4 酒标寄语 5 主题模板寄语
        /// </summary>
        public WishesType Type { get; set; }

        /// <summary>
        /// 关联酒标ID,当type=4时，需要传值
        /// </summary>
        public long? LabelBackID { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public PubWishGetListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}
