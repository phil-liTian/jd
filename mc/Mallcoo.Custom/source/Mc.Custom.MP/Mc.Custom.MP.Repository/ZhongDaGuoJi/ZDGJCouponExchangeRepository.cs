using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.ZhongDaGuoJi;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.ZhongDaGuoJi
{
    public class ZDGJCouponExchangeRepository : CustomBaseRepository_Mongo<ZDGJCouponExchange, long>
    {
        public ZDGJCouponExchangeRepository() : base()
        {

        }

        public async Task<Tuple<List<ZDGJCouponExchange>, long>> GetZDGJCouponExchangeist(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult, int pageindex, int pagesize)
        {
            var filter = GetFilter(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pagesize, (pageindex - 1) * pagesize);
            long count = await CountAsync(filter);
            return new Tuple<List<ZDGJCouponExchange>, long>(list, count);
        }

        public async Task<Tuple<List<ZDGJCouponExchange>, long>> GetZDGJCouponExchangeist(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult)
        {
            var filter = GetFilter(mallID, Mobile, CardNo, ExchangeTimeStart, ExchangeTimeEnd, ExchangeResult);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime));
            long count = await CountAsync(filter);
            return new Tuple<List<ZDGJCouponExchange>, long>(list, count);
        }

        private FilterDefinition<ZDGJCouponExchange> GetFilter(long mallID, string Mobile, string CardNo, DateTime? ExchangeTimeStart, DateTime? ExchangeTimeEnd, string ExchangeResult)
        {
            List<FilterDefinition<ZDGJCouponExchange>> filterList = new List<FilterDefinition<ZDGJCouponExchange>>
            {
                Filter.Where(x => x.MallID == mallID&&!x.IsDel)
            };
            if (!string.IsNullOrWhiteSpace(Mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile == Mobile));
            }
            if (!string.IsNullOrWhiteSpace(CardNo))
            {
                filterList.Add(Filter.Where(x => x.CardNo == CardNo));
            }
            if (ExchangeTimeStart.HasValue && ExchangeTimeEnd.HasValue)
            {
                filterList.Add(Filter.Where(x => x.ExchangeTime >= ExchangeTimeStart && x.ExchangeTime <= ExchangeTimeEnd));
            }
            if (!string.IsNullOrEmpty(ExchangeResult))
            {
                filterList.Add(Filter.Where(x => x.ExchangeResult == (ExchangeResult == "1")));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
