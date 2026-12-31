using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    /// <summary>
    /// 图片仓储
    /// </summary>
    public class PhotoRepo : ContentBaseRepository_Mongo<Entity.Photo, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<Entity.Photo>> GetListAsync(long mallID, PhotoType photoType)
        {
            long mid = (mallID == 0 ? 45 : mallID);
            MongoDB.Driver.FilterDefinition<Entity.Photo> filter = Filter.Where(x => x.RID == mid &&  x.Type == photoType && x.Status != Mall.Enum.Status.Deleted);
            MongoDB.Driver.SortDefinition<Entity.Photo> sort = Sort.Descending(x => x.ID);
            var result = await base.GetListAsync(filter, null, sort);

            return result;
        }
    }
}
