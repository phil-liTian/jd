using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 展示位置
    /// </summary>
    public class PageLocationRepo : ContentBaseRepository_Mongo<PageLocation, long>
    {
        /// <summary>
        /// 查询位置列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<PageLocation>> GetList()
        {
            var filter = Filter.Where(c => c.Status == Status.Normal);

            return await GetListAsync(filter);
        }
    }
}
