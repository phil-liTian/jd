using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.ChangeCouponSync
{
    /// <summary>
    /// 券变更接口后续补全任务压入Hangfire 工厂
    /// </summary>
    internal class ChangeSyncToHangfireFactory
    {
        /// <summary>
        /// 所有可用的实例
        /// </summary>
        private static IEnumerable<IChangeSyncToHangfire> syncToHangfires = ObjectFactory.GetInsByInterface<IChangeSyncToHangfire>();

        /// <summary>
        /// 获取对应变更类别的处理对象
        /// </summary>
        /// <param name="changeType">券变更类别</param>
        /// <returns></returns>
        internal static IChangeSyncToHangfire Get(CouponChangeType changeType)
        {
            return syncToHangfires.First(x => x.ChangeType == changeType);
        }
    }
}
