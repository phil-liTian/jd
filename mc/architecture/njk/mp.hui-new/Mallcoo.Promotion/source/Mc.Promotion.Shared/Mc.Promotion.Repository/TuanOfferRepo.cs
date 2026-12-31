using Mc.Mall.Enum;
using Mc.Mall.Repository.Base;
using Mc.Promotion.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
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
        /// <param name="IDList"></param>
        /// <returns></returns>
        public async Task<List<long>> GetGIDList(ILookup<long, Mall.Entity.ShopGroupon> shopGLookup)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ShelfStatus == ShelfStatusType.ShelfOn && !x.IsNotShow && x.ShowEndTime > DateTime.Now);

            var groupFilter = Filter.Empty;

            foreach(var shopG in shopGLookup)
            {
                IEnumerable<long> groupIDs = shopG.ToList().Select(x => x.GrouponID).Distinct();
                var mallGroupFilter = Filter.Where(x => x.MallId == shopG.Key && groupIDs.Contains(x.ID));
                groupFilter = groupFilter == Filter.Empty ? mallGroupFilter : Filter.Or(groupFilter, mallGroupFilter);
            }

            filter = Filter.And(filter, groupFilter);

            var projection = Projection.Include(x=>x.ID);

            //List<FilterDefinition<TuanOffer>> filterList = new List<FilterDefinition<TuanOffer>>();
            //filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
            //filterList.Add(Filter.Eq(x => x.ShelfStatus, ShelfStatusType.ShelfOn));
            //filterList.Add(Filter.In(x => x.ID, IDList));
            ////由于在投放的时候会给商户打上有团购的标记、所以这边还是需要修改关系表数据
            //filterList.Add(Filter.Eq(x => x.IsNotShow, false));
            ////过滤掉过期的团购（团购用展示的结束时间）
            //filterList.Add(Filter.Gte(x => x.ShowEndTime, DateTime.Now));
            //var filter = Filter.And(filterList);
            var result = await GetListAsync(filter: filter, projection: projection);
            List<long> gidList = null;
            if (result == null)
            {
                gidList = new List<long>();
            }
            else {
                gidList = result.Select(x => x.ID).ToList();
            }
            return gidList;
        }
    }
}
