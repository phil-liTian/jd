using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Enum;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 团购主表
    /// </summary>
    public class TuanOfferRepo : MallSPTuanBaseRepository_Mongo<TuanOffer, long>
    {
        /// <summary>
        /// 根据ID集合获取对应的TuanOffer团购集合
        /// 即将开始和进行中的团购都在可取范围
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<TuanOffer>> GetTuanOfferList(long mallID, List<long> IDList)
        {
            List<FilterDefinition<TuanOffer>> filterList = new List<FilterDefinition<TuanOffer>>();
            filterList.Add(Filter.Eq(x => x.MallId, mallID));
            filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            filterList.Add(Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn));
            filterList.Add(Filter.In(x => x.ID, IDList));
            //不在列表中展示的团购不查询出来
            filterList.Add(Filter.Eq(x => x.IsNotShow, false));
            //过滤掉过期的团购（团购用展示的开始时间）
            filterList.Add(Filter.Lte(x => x.ShowBeginTime, DateTime.Now));
            //过滤掉过期的团购（团购用展示的结束时间）
            filterList.Add(Filter.Gte(x => x.ShowEndTime, DateTime.Now));
            var filter = Filter.And(filterList);
            //排序
            var sortBy = Sort.Descending(x => x.Weight).Descending(x => x.CreateTime);
            return await GetListAsync(filter: filter, sort: sortBy);
        }
    }
}
