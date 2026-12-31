using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPlatformAccountRepository : IMongoRepository<PlatformAccount, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        Task UpdatePlatformCert(PlatformAccount account);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<PlatformAccount> GetPlatformAccountByMallIdAsync(long mallId);

        /// <summary>
        /// 获取已启用电商平台账号列表
        /// </summary>
        /// <returns></returns>
        Task<List<PlatformAccount>> GetPlatformAccountListAsync();
        /// <summary>
        /// 根据mallId和类型获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<PlatformAccount> GetPlatformAccountByMallIdAndTypeAsync(long mallId, ApplyChannelType type);

        /// <summary>
        /// 根据Id和类型获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        Task<PlatformAccount> GetPlatformAccountByIdAndTypeAsync(long id, ApplyChannelType type);
        /// <summary>
        /// 根据mallId获取电商平台账号列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<List<PlatformAccount>> GetPlatformAccountListByMallId(long mallId);

        /// <summary>
        /// 根据进件类别获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="applyCategory"></param>
        /// <returns></returns>
        Task<PlatformAccount> GetPlatformAccountByApplyCategory(long id, long mallId, ApplyCategories applyCategory);

        /// <summary>
        /// 根据支付渠道获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<PlatformAccount> GetPlatformAccountByPayChannel(long id, long mallId, int channel);
    }
}
