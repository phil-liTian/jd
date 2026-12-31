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
    public class CouponComboineOrderRepository : MLong_CustomRepostory<CouponComboineOrder>
    {
        public async Task<Tuple<List<CouponComboineOrder>, long>> TupleList(CouponComboineOrder entity, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(o => o.MallID, entity.MallID);
            if (entity.CouponComboineConfigId > 0)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.CouponComboineConfigId, entity.CouponComboineConfigId));
            }
            if (entity.UID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.UID, entity.UID));
            }
            if (string.IsNullOrWhiteSpace(entity.CardNo) == false)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.CardNo, entity.CardNo));
            }
            if (string.IsNullOrWhiteSpace(entity.Mobile) == false)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Mobile, entity.Mobile));
            }
            if (entity.Status != Enum.Coupons.CouponComboine.OrderStatus.None)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Status, entity.Status));
            }
            return await TupleList(filter, Sort.Descending(o => o.ID), pageIndex: pageIndex, pageSize: pageSize);
        }

    }
}
