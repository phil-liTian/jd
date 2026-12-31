using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Util
{
    /// <summary>
    /// 守护进程，独立线程
    /// </summary>
    public interface IDaemons
    {
        /// <summary>
        /// 设置定时任务
        /// </summary>
        /// <param name="timerTask"></param>
        void Set(TimerTask timerTask);

        /// <summary>
        /// 开始执行
        /// </summary>
        void Start();
    }
}
