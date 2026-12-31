using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存公共素材库寄语接口入参
    /// </summary>
    public class PubWishSaveRequest
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 寄语示例内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 1 公共寄语 2 主题寄语  4 酒标寄语  5 主题模板寄语
        /// </summary>
        public WishesType Type { get; set; }

        /// <summary>
        /// 关联酒标ID
        /// </summary>
        public long LabelBackID { get; set; }  
        
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }


        public PubWishSaveRequest()
        {
            
        }

    }
}
