using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    /// 猫管家投放表针对冻结使用
    /// </summary>
    [DependencyIoc(typeof(CatPutInCouponManageService))]
    public class CatPutInCouponManageService
    {
        /// <summary>
        /// 猫管家投放针对冻结使用
        /// </summary>
        private CatPutInCouponManageRespository catPutMRes
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatPutInCouponManageRespository>();
            }
        }

        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert_Async(CatPutInCouponManage entity)
        {
            await catPutMRes.Insert_Async(entity: entity);
        }

        /// <summary>
        /// 修改库存
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="picmid">投放ID</param>
        /// <param name="storeCount">修改数量</param>
        /// <returns></returns>
        public async Task<CatPutInCouponManage> ModifyManage(long mallId, long picmid, int storeCount)
        {
            return await catPutMRes.ModifyManage(mallId: mallId, picmid: picmid, storeCount: storeCount);
        }

        /// <summary>
        /// 根据投放IDList查询
        /// </summary>
        /// <param name="picmidList"></param>
        /// <returns></returns>
        public async Task<List<CatPutInCouponManage>> GetListByPICMIDList(List<long> picmidList)
        {
            return await catPutMRes.GetListByPICMIDList(picmidList: picmidList);
        }

    }
}
