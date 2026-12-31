using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Service.UseStateNotifyService
{
    /// <summary>
    /// 券变更通知业务 工厂
    /// </summary>
    internal class UseStateNotifyFactory
    {
        /// <summary>
        /// 所有可用的实例
        /// </summary>
        private static IEnumerable<IUseStateNotify> instances => ObjectFactory.GetInsByInterface<IUseStateNotify>();

        /// <summary>
        /// 获取对应变更类别的处理对象
        /// </summary>
        /// <param name="changeType">券变更类别</param>
        /// <returns></returns>
        internal static IUseStateNotify Get(CouponChangeType changeType)
        {
            return instances.First(x => x.ChangeType == changeType);
        }
    }
}
