using Mc.OpenPlatform.Entity.Basic;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 应用密钥表-异步仓储
    /// </summary>
    public class AppKeyRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AppKey, long>
    {
        /// <summary>
        /// 通过公钥查询
        /// </summary>
        /// <param name="PublicKey">公钥</param>
        /// <returns></returns>
        public Task<AppKey> GetByPublicKey(string PublicKey)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(AppKey.PublicKey),PublicKey));
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 通过APPID查询（有效秘钥）
        /// </summary>
        /// <param name="appID"></param>
        /// <returns></returns>
        public Task<AppKey> GetByAppID(string appID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(AppKey.AppIDList), appID),
                Filter.Eq(nameof(AppKey.AnnulID), 0));

            return this.GetAsync(filter);
        }

        /// <summary>
        /// 获取秘钥列表
        /// </summary>
        /// <param name="devId"></param>
        /// <returns></returns>
        public Task<List<AppKey>> GetListByDevID(long devId)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(AppKey.DeveloperInfoID), devId),
                Filter.Eq(nameof(AppKey.AnnulID), 0));

            return this.GetListAsync(filter);
        }

    }
}
