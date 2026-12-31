using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Coupons.Comboine;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Coupons
{
    public class CouponComboineRepository : Base.BaseRepositoryWithConvertStatus<CouponComboineConfig, long>
    {
        public async Task<Tuple<List<CouponComboineConfig>, long>> TupleList(long mallId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, mallId), Filter.Eq(o => o.IsDel, false));
            return await TupleList(filter, Sort.Descending(o => o.StartTime).Ascending(o => o.Status).Descending(o=>o.ID), pageIndex: pageIndex, pageSize: pageSize);
        }

        public async Task UpdateSingleAsync(CouponComboineConfig entity)
        {
            //var updater = Update.Set(o => o.Status, entity.Status)
            //    .Set(o => o.Name, entity.Name)
            //    .Set(o => o.StartTime, entity.StartTime)
            //    .Set(o => o.EndTime, entity.EndTime)
            //    .Set(o => o.ShopIds, entity.ShopIds)
            //    .Set(o => o.CouponRuleList, entity.CouponRuleList)
            //    ;
            await base.UpdateSingleAsync(null, entity);
        }

        public async Task ChangeStatus(CouponComboineConfig entity)
        {
            await UpdateSingleAsync(null, Update.Set(o => o.Status, entity.Status), entity);
        }

        public async Task<List<CouponComboineConfig>> GetTimeOverlapList(CouponComboineConfig entity)
        {
            var filter = Filter.Where(o => o.MallID == entity.MallID && o.Status != Enum.Coupons.CouponComboine.Status.Freeze && ((o.StartTime <= entity.StartTime && o.EndTime >= entity.StartTime) || (o.StartTime <= entity.EndTime && o.EndTime >= entity.EndTime)));
            //var filter = Filter.And(Filter.Gte(o => o.StartTime, entity.StartTime), Filter.Lte(o => o.EndTime, entity.StartTime));
            //filter = Filter.Or(filter, Filter.And(Filter.Gte(o => o.StartTime, entity.EndTime), Filter.Lte(o => o.EndTime, entity.EndTime)));
            //filter = Filter.And(filter, Filter.And(Filter.Where(o => o.MallID == entity.MallID && o.Status != Enum.Coupons.CouponComboine.Status.Freeze)));
            return await GetListAsync(filter);
        }

        protected override void ConvertStatus(CouponComboineConfig entity)
        {
            if (entity != null)
            {
                DateTime now = DateTime.Now;
                switch (entity.Status)
                {
                    case Enum.Coupons.CouponComboine.Status.None:
                    case Enum.Coupons.CouponComboine.Status.Effective:
                    case Enum.Coupons.CouponComboine.Status.ToBeEffective:
                        if (entity.EndTime < now)
                        {
                            entity.Status = Enum.Coupons.CouponComboine.Status.Invalid;
                        }
                        else if (entity.StartTime > now)
                        {
                            entity.Status = Enum.Coupons.CouponComboine.Status.ToBeEffective;
                        }
                        else
                        {
                            entity.Status = Enum.Coupons.CouponComboine.Status.Effective;
                        }
                        break;
                }
            }
        }
    }
}
