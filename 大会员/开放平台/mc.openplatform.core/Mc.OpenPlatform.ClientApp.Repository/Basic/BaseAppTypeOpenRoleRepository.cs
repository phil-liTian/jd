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
    /// 基础应用类型角色关联表--异步仓储
    /// </summary>
    public class BaseAppTypeOpenRoleRepositoryAsync : OpenPlatformBaseRepositoryAsync_Mongo<BaseAppTypeOpenRole, long>
    {
        /// <summary>
        /// 通过应用类型ID查询
        /// </summary>
        /// <param name="AppTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<BaseAppTypeOpenRole> GetByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.AppTypeID), AppTypeID);
            return this.GetAsync(filter);
        }

        /// <summary>
        /// 通过应用类型ID查询
        /// </summary>
        /// <param name="AppTypeID">应用类型ID</param>
        /// <returns></returns>
        public Task<List<BaseAppTypeOpenRole>> GetListByAppTypeID(long AppTypeID)
        {
            var filter = Filter.Eq(nameof(BaseAppTypeOpenRole.AppTypeID), AppTypeID);
            return this.GetListAsync(filter);
        }
    }
}
