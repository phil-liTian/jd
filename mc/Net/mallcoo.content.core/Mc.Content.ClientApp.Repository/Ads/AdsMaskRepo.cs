using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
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
    public class AdsMaskRepo : ContentBaseRepository_Mongo<AdsMask, long>
    {

        /// <summary>
        /// 通过页面ID获取有效的遮罩广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<AdsMask>> GetList(AdsMaskRequest request)
        {
            var now = DateTime.Now;

            var filter = Filter.Where(c => c.MallID == request.Mid && c.Status == Status.Normal && c.RefPageID == request.Pid && c.StartTime <= now && c.EndTime > now);
            var sort = Sort.Descending(c => c.UserGroup).Descending(c => c.Rank).Descending(c => c.UpdateTime);
            var list = await GetListAsync(filter, sort: sort);

            return list;
        }

    }
}
