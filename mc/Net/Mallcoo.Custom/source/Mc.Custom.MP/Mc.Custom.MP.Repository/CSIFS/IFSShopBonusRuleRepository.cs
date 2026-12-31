using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ChangShaIFS;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.CSIFS
{
    /// <summary>
    /// 
    /// </summary>
    public class IFSShopBonusRuleRepository : CustomBaseRepository_Mongo<IFSShopConsumeBonusRule, long>
    {
        public async Task<IFSShopConsumeBonusRule> GetShopBonusRule(long ID)
        {
            return await base.GetAsync(s => s.ID == ID && !s.IsDel && s.Status != Enum.Common.Status.Delete);
        }
        public async Task<IFSShopConsumeBonusRule> FreezedShopBonusRule(long ID, long userID, string userName)
        {
            return await base.FindOneAndUpdateAsync(s => s.ID == ID, x => x.Set(f => f.Status, Enum.Common.Status.Freezed).Set(f => f.UpdateTime, DateTime.Now).Set(f => f.Updator, userName).Set(f => f.UpdatorID, userID));
        }

        public async Task NormalShopBonusRule(long ID, long userID, string userName)
        {
            await base.UpdateOneAsync(s => s.ID == ID, x => x.Set(f => f.Status, Enum.Common.Status.Normal).Set(f => f.UpdateTime, DateTime.Now).Set(f => f.Updator, userName).Set(f => f.UpdatorID, userID));
        }

        public async Task<IFSShopConsumeBonusRule> DeleteStatusShopBonusRule(long ID, long userID, string userName)
        {
            return await base.FindOneAndUpdateAsync(s => s.ID == ID, x => x.Set(f => f.Status, Enum.Common.Status.Delete).Set(f => f.UpdateTime, DateTime.Now).Set(f => f.Updator, userName).Set(f => f.UpdatorID, userID));
        }

        /// <summary>
        /// 物理删除
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task DeleteShopBonusRule(long ID)
        {
            await base.DeleteOneAsync(s => s.ID == ID);
        }

        public async Task<Tuple<List<IFSShopConsumeBonusRule>, long>> GetShopBonusRules(long mallID, string ruleTitle, string shopName, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, ruleTitle, shopName);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<IFSShopConsumeBonusRule>, long>(list, count);
        }

        private FilterDefinition<IFSShopConsumeBonusRule> GetFilter(long mallID, string ruleTitle, string shopName)
        {
            List<FilterDefinition<IFSShopConsumeBonusRule>> filterList = new List<FilterDefinition<IFSShopConsumeBonusRule>>
            {
                Filter.Where(x => x.MallID == mallID&&!x.IsDel&&x.Status!=Enum.Common.Status.Delete)
            };
            if (!string.IsNullOrWhiteSpace(ruleTitle))
            {
                filterList.Add(Filter.Where(x => x.RuleTitle.Contains(ruleTitle)));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                filterList.Add(Filter.Where(x => x.Shops.Any(f => f.ShopName.Contains(shopName))));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
