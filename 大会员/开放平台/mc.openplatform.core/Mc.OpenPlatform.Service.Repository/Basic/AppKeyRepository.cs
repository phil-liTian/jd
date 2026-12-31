using Mc.OpenPlatform.Entity.Basic;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository.Basic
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
                Filter.Eq(nameof(AppKey.PublicKey), PublicKey));
            return this.GetAsync(filter);
        }
    }
}
