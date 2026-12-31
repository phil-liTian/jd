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
    /// 应用类型角色关联表--异步仓储
    /// </summary>
    public class AppTypeOpenRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<AppTypeOpenRole, long>
    {
        /// <summary>
        /// 通过应用类型ID查询
        /// </summary>
        /// <param name="AppTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<AppTypeOpenRole> GetByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), AppTypeID);
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 通过应用类型ID查询
        /// </summary>
        /// <param name="AppTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<List<AppTypeOpenRole>> GetListByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), AppTypeID);
            return this.GetListAsync(filter);
        }
    }
}
