using Mc.Custom.Entity.Coupons;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public static class ConsumeCouponBusiness
    {
        private static ConsumeCouponRepository consumeCouponRepository = MongoDB.Repository.RepositoryContainer.Resolve<ConsumeCouponRepository>();
        public async static Task AddListAsync(IEnumerable<ConsumeCouponInfo> consumeCoupons)
        {
            foreach (var item in consumeCoupons)
            {
                await consumeCouponRepository.UpdateOneByWinSAsync(item);
            }
        }

        public async static Task AddAsync(ConsumeCouponInfo entity)
        {
            await consumeCouponRepository.UpdateOneByWinSAsync(entity);
        }

        public async static Task<Tuple<List<ConsumeCouponInfo>, long>> GetListAsync(long mallId, int pageIndex, int pageSize, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", long shopId = 0, string couponName = "", double couponAmount = 0, double deductible = 0, int status = 0)
        {
            return await consumeCouponRepository.GetListAsync(mallId, pageIndex, pageSize, uid, cardNo, mobile, tradeSerialNo, tradeAmount, startTime, endTime, shopName, shopId, deductible, couponName, couponAmount, status);
        }

        public async static Task<List<ConsumeCouponInfo>> GetListAsync(long mallId, long uid = 0, string cardNo = "", string mobile = "", string tradeSerialNo = "", double tradeAmount = 0, DateTime? startTime = null, DateTime? endTime = null, string shopName = "", long shopId = 0, string couponName = "", double couponAmount = 0, double deductible = 0, int status = 0)
        {
            return await consumeCouponRepository.GetListAsync(mallId, uid, cardNo, mobile, tradeSerialNo, tradeAmount, startTime, endTime, shopName, shopId, deductible, couponName, couponAmount, status);
        }

        public async static Task UpdateOneAsync(ConsumeCouponInfo entity)
        {
            await consumeCouponRepository.UpdateOneAsync(o => o.MallID == entity.MallID && o.ShopID == entity.ShopID && o.CouponID == entity.CouponID, entity, isUpsert: true);
        }
        public async static Task UpdateOneByWinSAsync(ConsumeCouponInfo entity)
        {
            await consumeCouponRepository.UpdateOneByWinSAsync(entity);
        }
        public async static Task UpdateOneAsync(System.Linq.Expressions.Expression<Func<ConsumeCouponInfo, bool>> whereExp, ConsumeCouponInfo entity)
        {
            await consumeCouponRepository.UpdateOneAsync(whereExp, entity);
        }

        public async static Task RemoveListAsync(List<long> ids)
        {
            await consumeCouponRepository.DeleteManyAsync(o => ids.Contains(o.ID));
        }
        public async static Task Remove(long mallId, long couponId)
        {
            await consumeCouponRepository.DeleteOneAsync(o => o.MallID == mallId && o.CouponID == couponId);
        }
    }
}
