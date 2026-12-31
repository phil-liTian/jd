using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.Repository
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
        public async Task<AppTypeOpenRole> GetByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), AppTypeID);
            return await this.GetAsync(filter);
        }

        /// <summary>
        /// 通过应用类型ID查询集合
        /// </summary>
        /// <param name="AppTypeID">应用类型ID</param>
        /// <returns></returns>
        public async Task<List<AppTypeOpenRole>> GetListByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(AppTypeOpenRole.AppTypeID), AppTypeID);
            return await this.GetListAsync(filter);
        }
    }
}
