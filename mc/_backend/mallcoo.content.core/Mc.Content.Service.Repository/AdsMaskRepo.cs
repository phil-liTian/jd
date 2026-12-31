using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Content.Service.ContractModel.Advers.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Content.Enum;
using MongoDB.Driver;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 遮罩广告
    /// </summary>
    public class AdsMaskRepo : ContentBaseRepository_Mongo<AdsMask, long>
    {
        /// <summary>
        /// 查询有效的列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<AdsMask>> GetList(GetAdsMaskDetailRequest request)
        {
            var now = DateTime.Now;

            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == Status.Normal && c.RefPageID == request.MaskID && c.StartTime <= now && c.EndTime > now);
            var sort = Sort.Descending(c => c.UserGroup).Descending(c => c.Rank).Descending(c => c.UpdateTime);
            var list = await GetListAsync(filter, sort: sort);

            return list;
        }
    }
}
