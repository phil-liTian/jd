using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.HGY;
using Mc.Custom.Entity.LD;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.HXDCoupon
{

    public class HXDCouponRebateRepository : CustomBaseRepository_Mongo<HXDCouponRebate, long>
    {

        /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<HXDCouponRebate>, long>> GetCouponRebateList(long? mallID, string name, long? aID, int pageSize, int pageIndex)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(name)));
            }
            if (aID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(e => e.ID == aID));
            }
            var sort = Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);
            var count = await base.CountAsync(filter);

            if (pageIndex == 0)
            {
                var allList = await base.GetListAsync(filter, sort: sort);
                return new Tuple<List<HXDCouponRebate>, long>(allList, count);
            }

            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<HXDCouponRebate>, long>(list, count);

        }

        /// <summary>
        /// 获取记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<HXDCouponRebate> GetCouponRebateByID(long aid)
        {
            return await base.GetAsync(aid);
        }


        [BzLogAdviceAsync(
             BzType = 37,
             ConnName = "MongoDB_SP_Mall",
             DBName = "SP_Custom",
             EntityName = "Mc.Custom.Entity.Coupons.HXDCouponRebate")]
        public async Task UpdateCouponRebateAsync(long id, HXDCouponRebate right)
        {
            await UpdateOneAsync(e => e.ID == id, right);
        }

        /// <summary>
        /// 更新核销信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateCouponRebate(HXDCouponRebate model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            await base.UpdateOneAsync(filter, model);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertCouponRebate(HXDCouponRebate model)
        {
            await base.InsertAsync(model);
        }


    }
}
