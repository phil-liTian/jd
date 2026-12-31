using Mallcoo.Lib.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    public class PubWishesModel
    {
        /// <summary>
        /// 配置Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 寄语示例内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 1 公共寄语  4 酒标寄语
        /// </summary>
        public WishesType Type { get; set; }

        /// <summary>
        /// 关联酒标ID
        /// </summary>
        public long LabelBackID { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }
    }
}
