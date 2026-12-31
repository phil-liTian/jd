using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class VerSionConfigRepo: BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.VerSionConfig, string>
    {
    //    public async Task<VerSionConfig> GetBindCarInfo(long mallId, string plateNo, string mobile, string cardNo, int pageIndex = 1, int pageSize = 10)
    //    {
    //        var filter = GetFilter(mallId);
    //        var list = await GetAsync(x=>x.MallID==);
    //        return list;
    //    }

    //    /// <summary>
    //    /// 查询条件整合
    //    /// </summary>
    //    /// <param name="mallId"></param>
    //    /// <param name="startTime"></param>
    //    /// <param name="endTime"></param>
    //    /// <param name="status"></param>
    //    /// <param name="key"></param>
    //    /// <returns></returns>
    //    public FilterDefinition<VerSionConfig> GetFilter(long mallId)
    //    {
    //        List<FilterDefinition<VerSionConfig>> filterList = new List<FilterDefinition<VerSionConfig>>();

    //        filterList.Add(Filter.Where(x => x.MallID == mallId));

    //        var filter = Filter.And(filterList);
    //        return filter;
    //    }
    }
}
