using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository.PageBuild
{
    /// <summary>
    /// 查询主题色
    /// </summary>
    public class ThemeConfigRepository : MallSPBaseRepository_Mongo<ThemeConfig, long>
    {
        /// <summary>
        /// 根据商场ID查询主题色配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<ThemeConfig> GetByMallID(long mallID)
        {
            var filter = Filter.Eq(x => x.MallId, mallID);
            return await base.GetAsync(filter);
        }
    }
}
