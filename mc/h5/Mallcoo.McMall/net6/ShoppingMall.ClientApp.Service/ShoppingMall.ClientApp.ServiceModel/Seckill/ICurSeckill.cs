using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public interface ICurSeckill
    {
        /// <summary>
        /// 是否正在秒杀
        /// </summary>
        bool IsInSeckill { get; set; }
        /// <summary>
        /// 当前秒杀id
        /// </summary>
        long SeckillID { get; set; }
        /// <summary>
        /// 当前秒杀开始时间（IsInSeckill=true有效）
        /// </summary>
        DateTime SeckillBeginTime { get; set; }
        /// <summary>
        /// 当前秒杀结束时间（IsInSeckill=true有效）
        /// </summary>
        DateTime SeckillEndTime { get; set; }
    }
}
