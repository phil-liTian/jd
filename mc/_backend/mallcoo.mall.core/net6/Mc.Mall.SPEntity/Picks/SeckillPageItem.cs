using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 秒杀
    /// </summary>
    public class SeckillPageItem : BasePageItem
    {
        /// <summary>
        /// 秒杀构造
        /// </summary>
        public SeckillPageItem()
        {
            PageAsse = PageAsse.Seckill;
        }
    }
}
