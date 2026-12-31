using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.IProvider;

namespace Mc.PayCenter.PaymentProvider.BasicProvider
{
    /// <summary>
    /// 基类基础信息处理
    /// </summary>
    /// <typeparam name="TAccount"></typeparam>
    public abstract class BaseBasicProvider<TAccount> : IBasicProvider where TAccount : BaseApplyAccount
    {
        /// <summary>
        /// 获取基础信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="msgType"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public abstract  Task<string> GetBasicMessage(long mallId,string msgType, object param);
    }
}
