using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 浮标
    /// </summary>
    public class BuoyPageItem : BasePageItem
    {
        /// <summary>
        /// 浮标图
        /// </summary>
        public MenuItem BuoyMenuItem { get; set; }

        /// <summary>
        /// 秒杀构造
        /// </summary>
        public BuoyPageItem()
        {
            PageAsse = PageAsse.Buoy;
            BuoyMenuItem = new MenuItem();
        }
    }
}
