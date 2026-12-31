using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 普通秒杀
    /// </summary>
    public class GeneralSeckillPageItem : BasePageItem
    {
        /// <summary>
        /// 秒杀构造
        /// </summary>
        public GeneralSeckillPageItem()
        {
            PageAsse = PageAsse.General_Seckill;
        }
    }
}
