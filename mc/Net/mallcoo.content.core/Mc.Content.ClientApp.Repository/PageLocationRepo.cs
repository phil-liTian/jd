using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    /// <summary>
    /// 遮罩广告
    /// </summary>
    public class PageLocationRepo : ContentBaseRepository_Mongo<PageLocation, long>
    {
        /// <summary>
        /// 页面
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<PageLocation>> GetList()
        {
            var filter = Filter.Where(c => c.Status ==Status.Normal);
            
            var list = await GetListAsync(filter);

            return list;
        }
    }
}
