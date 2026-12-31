using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IService
{
    public interface IPlatformAccountService
    {

        /// <summary>
        /// 获取平台相关账号，等后期进行账号重新整理，暂时先这样写
        /// </summary>
        Task<TAccount> GetPlatfromAccount<TAccount>(long mallId, int channel, long platformId = 0) where TAccount : BasePayAccount;

        /// <summary>
        /// 通过服务商Id，获取
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="spAccountId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<TAccount> GetPlatfromAccountByAccountId<TAccount>(long spAccountId, int channel) where TAccount : BasePayAccount;

        /// <summary>
        /// 提供服务商相关账号数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PayResponse<PlatformAccountResult>> GetPlatformAccounts(PlatformAccountRequest request);

        /// <summary>
        /// 根据进件渠道获取平台账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="applyChannel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        Task<TAccount> GetPlatfromAccountByApplyChannel<TAccount>(long mallId, ApplyChannelType applyChannel, long platformId = 0) where TAccount : BaseApplyAccount;

        /// <summary>
        /// 根据关联渠道获取平台账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="relateChannel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        Task<TAccount> GetPlatfromAccountByRelateChannel<TAccount>(long mallId, ApplyCategories relateChannel, long platformId = 0) where TAccount : BaseRelateAccount;
    }
}
