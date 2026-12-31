using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util.Cache.Cache.ExpireTime
{
    //
    // 摘要:
    //     间隔类别
    public enum IntervalType
    {
        //
        // 摘要:
        //     无意义 | 0
        None,
        //
        // 摘要:
        //     指定秒钟间隔 | 1
        Second,
        //
        // 摘要:
        //     指定分钟间隔 | 2
        Minute,
        //
        // 摘要:
        //     指定小时间隔 | 3
        Hour
    }
}
