using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 团购秒杀
    /// </summary>
    public class TuanSeckillPageItem : BasePageItem
    {
        /// <summary>
        /// 团购秒杀构造
        /// </summary>
        public TuanSeckillPageItem()
        {
            PageAsse = PageAsse.Tuan_Seckill;
        }
    }
}
