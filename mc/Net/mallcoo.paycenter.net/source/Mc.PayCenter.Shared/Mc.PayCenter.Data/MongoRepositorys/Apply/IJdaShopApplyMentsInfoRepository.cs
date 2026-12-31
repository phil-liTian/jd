using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 京东进件信息仓储
    /// </summary>
    public interface IJdaShopApplyMentsInfoRepository : IMongoRepository<JdaShopApplyMentsInfo, long>
    {
        /// <summary>
        /// 根据商户支付账号Id获取进件信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        Task<JdaShopApplyMentsInfo> GetInfoByShopAccountId(long accountId);
        /// <summary>
        /// 更新进件信息
        /// </summary>
        /// <param name="info"></param>
        /// <returns></returns>
        Task<bool> ModifyApplyMentInfo(JdaShopApplyMentsInfo info);


        /// <summary>
        /// 获取京东所有进件信息
        /// </summary>
        /// <returns></returns>
        Task<List<JdaShopApplyMentsInfo>> QueryJdaApplyMentsInfo();


        /// <summary>
        /// 更新京东聚合进件渠道
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<bool> UpdateJdaApplyChannels(JdaShopApplyMentsInfo model);
    }
}
