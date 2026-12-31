using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.Restaurant
{
    public enum BookPosition
    {
        /// <summary>
        /// 大厅
        /// </summary>
        Hall = 10,
        /// <summary>
        /// 包房
        /// </summary>
        Box = 20,
        /// <summary>
        /// 必须包房
        /// </summary>
        MustBox = 30
    }

    public enum BookStatus
    {
        /// <summary>
        /// 已确认
        /// </summary>
        Confirm = 1,
        /// <summary>
        /// 未处理
        /// </summary>
        Untreated = 2,
        /// <summary>
        /// 已就餐
        /// </summary>
        Eated = 3,
        /// <summary>
        /// 未就餐
        /// </summary>
        UnEated = 4,
        /// <summary>
        /// 已取消
        /// </summary>
        Canceled = -1,
        /// <summary>
        /// 已删除
        /// </summary>
        Deleted = 5,
        /// <summary>
        /// 留座
        /// </summary>
        Reserved = 6,
        /// <summary>
        /// 就餐中
        /// </summary>
        Eating = 7,
        /// <summary>
        /// 商户拒绝
        /// </summary>
        Refused = 8,
        /// <summary>
        /// 正在处理中
        /// </summary>
        Processing = 9
    }
}
