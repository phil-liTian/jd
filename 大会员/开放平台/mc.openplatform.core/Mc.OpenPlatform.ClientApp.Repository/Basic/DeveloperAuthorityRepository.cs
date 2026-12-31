using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 开发者权限-异步仓储
    /// </summary>
    public class DeveloperAuthorityRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<DeveloperAuthority, long>
    {
        #region 通过[开发者ID]和[权限ID]查询

        /// <summary>
        /// 通过[开发者ID]和[权限ID]查询
        /// </summary>
        /// <param name="DevID">开发者ID</param>
        /// <param name="AuthID">权限ID</param>
        /// <returns></returns>
        public Task<List<DeveloperAuthority>> GetAllByDevID(long DevID, long AuthID)
        {
            var filter = Filter.And(Filter.Eq(nameof(DeveloperAuthority.DeveloperInfoID), DevID), Filter.Eq(nameof(DeveloperAuthority.AuthorityID), AuthID));
            return this.GetListAsync(filter);
        }

        #endregion
    }
}
