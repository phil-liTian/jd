using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.PageBuild
{
    /// <summary>
    /// 导航栏
    /// </summary>
    public class IndexNavigatorRepo : MallSPBaseRepository_Mongo<IndexNavigator, long>
    {
        #region 获取导航栏
        /// <summary>
        /// 获取导航栏
        /// </summary>
        /// <param name="id">编号</param>
        /// <returns></returns>
        public async Task<IndexNavigator> GetByID(long id)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var projection = Projection.Include(x => x.SideBar)
                                       .Include(x => x.SideBarContent)
                                       .Include(x => x.SideBarStyle4Content);
            return await base.GetAsync(filter: filter, projection: projection);
        }

        #endregion
    }
}
