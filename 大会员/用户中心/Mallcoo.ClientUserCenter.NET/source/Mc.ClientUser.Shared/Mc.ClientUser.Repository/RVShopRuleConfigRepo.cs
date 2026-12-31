using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.OutSourcing;
using MongoDB.Driver;
using Mallcoo.BzLog.AOP;
using System.Linq.Expressions;
using MongoDB.Bson;

namespace Mc.ClientUser.Repository
{
    public class RVShopRuleConfigRepo : ClientUserBase_OPLog_Repository_Mongo<RVShopRuleConfig, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<RVShopRuleConfig>> GetList(long? mallID, long? shopID, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, shopID, shopName);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            var rlis = list.ToList();
            return rlis;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, long? shopID, string shopName)
        {
            var filter = GetFilter(mallID, shopID, shopName);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        private FilterDefinition<RVShopRuleConfig> GetFilter(long? mallID, long? shopID, string shopName)
        {
            List<FilterDefinition<RVShopRuleConfig>> filterList = new List<FilterDefinition<RVShopRuleConfig>>();

            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            filterList.Add(Filter.Eq(x => x.Status, Mc.Mall.Enum.Status.Normal));
            var filter = Filter.And(filterList);

            return filter;
        }
        [BzLogAdviceAsync(BzType = 9, ConnName = "MongoDB_UserCenter", DBName = "SP_UserCenter", EntityName = "Mc.ClientUser.Entity.OutSourcing.RVShopRuleConfig")]
        public override async Task UpdateAsync(Expression<Func<RVShopRuleConfig, bool>> filterExp, RVShopRuleConfig entity, BsonDocument entityold)
        {
            await base.UpdateAsync(filterExp, entity, entityold);
        }
    }
}
