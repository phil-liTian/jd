using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 任务处理状态
    /// </summary>
    public enum ExecuteStatus
    {
        /// <summary>
        /// 待执行
        /// </summary>
        None = 0,
        /// <summary>
        /// 执行中
        /// </summary>
        Executing = 100,
        /// <summary>
        /// 占用退还中（批次正在退还占用）
        /// </summary>
        OnReturn = 101,
        /// <summary>
        /// 执行成功
        /// </summary>
        ExecuteSuccess = 200,
        /// <summary>
        /// 结算成功
        /// </summary>
        SettlementSuccess = 201,
        /// <summary>
        /// 执行失败
        /// </summary>
        ExecuteFaild = 300
    }
}