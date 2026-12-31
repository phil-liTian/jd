using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models
{
    /// <summary>
    /// 菜单
    /// </summary>
    public class Menu
    {
        /// <summary>
        /// ID
        /// </summary>
        public int ID { get; set; }

        /// <summary>
        /// li标签Class
        /// </summary>
        public string LIClassName { get; set; }

        /// <summary>
        /// li标签Style
        /// </summary>
        public string LIStyle { get; set; }

        /// <summary>
        /// i标签Class
        /// </summary>
        public string IClassName { get; set; }

        /// <summary>
        /// A标签
        /// </summary>
        public A ALabel { get; set; }

        /// <summary>
        /// 菜单级别（0代表顶级，其余数字代表上一级的ID）
        /// </summary>
        public int Level { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public Menu()
        {
            ALabel = new A();
            Level = 0;
        }
    }
}