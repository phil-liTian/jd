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
    /// 浮动广告
    /// </summary>
    public class AdsFloatRepo : ContentBaseRepository_Mongo<AdsFloat, long>
    {

        /// <summary>
        /// 通过页面ID获取有效的浮动广告
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<AdsFloat>> GetList(AdsFloatRequest request)
        {
            var now = DateTime.Now;

            var filter = Filter.Where(c => c.MallID == request.MallID && c.Status == Status.Normal && c.StartTime <= now && c.EndTime > now && (c.RefPageID == request.Pid || c.RefPageID == 3) && !c.IsDel);
            var sort = Sort.Descending(c => c.UserGroup).Descending(c => c.Rank).Descending(c => c.UpdateTime);
            var list = await GetListAsync(filter, sort: sort);

            return list;
        }

    }
}
