using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    ///  停车费减免预算
    /// </summary>
    public class ShopReductionBudgetRepo : BaseRepository<ShopReductionBudgetData, string>
    {
        public ShopReductionBudgetRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="Amount"></param>
        /// <param name="isDeduct"></param>
        /// <returns></returns>
        public async Task<bool> OperateItem(long mallID, long shopID, int Amount, bool isDeduct = true)
        {
            var filter = Filter.And(Filter.Eq(x => x.MallID, mallID));
            //if (shopID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(x => x.ShopID, shopID));
            }
            var update = Update.Inc(x => x.LeftAmount, Amount);
            if (isDeduct)
            {
                filter &= Filter.Gte(x => x.LeftAmount, Amount);
                update = Update.Inc(x => x.LeftAmount, -Amount);
            }
            var r = await FindOneAndUpdateAsync(filter, update);
            return r != null;
        }

        public async Task<ShopReductionBudgetData> GetModel(long MallID, long ShopID)
        {
            var filter = GetFilter(MallID, ShopID);
            var list = await GetAsync(filter, null, Sort.Descending(x => x.ID));
            return list;
        }

        public FilterDefinition<ShopReductionBudgetData> GetFilter(long MallID, long ShopID)
        {
            List<FilterDefinition<ShopReductionBudgetData>> filterList = new List<FilterDefinition<ShopReductionBudgetData>>();

            filterList.Add(Filter.Where(x => x.MallID == MallID && x.ShopID == ShopID));

            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
