using Mc.Custom.Entity.Coupons.Comboine;
using Mc.Custom.MP.Repository.Coupons;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.Coupons
{
    /// <summary>
    /// 券组合
    /// </summary>
    public class CouponComboineBusiness : BaseBusiness
    {

        CouponComboineRepository configRepository => RepositoryContainer.Resolve<CouponComboineRepository>();
        CouponComboineOrderRepository orderRepository => RepositoryContainer.Resolve<CouponComboineOrderRepository>();

        public async Task<CouponComboineConfig> GetConfigAsync(long mallId, long id)
        {
            return await configRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }

        public async Task<Tuple<List<CouponComboineConfig>, long>> GetConfigPageList(long mallId, int pageIndex, int pageSize)
        {
            return await configRepository.TupleList(mallId, pageIndex, pageSize);
        }

        public async Task SaveConfig(CouponComboineConfig entity)
        {
            SetOperatorInfo(entity);
            entity.Status = Enum.Coupons.CouponComboine.Status.Freeze;
            if (entity.ID == 0)
            {
                await configRepository.InsertAsync(entity);
            }
            else
            {
                await configRepository.UpdateSingleAsync(entity);
            }
        }

        public async Task<Tuple<bool, string>> ChangeConfigStatus(CouponComboineConfig entity)
        {
            if (entity.ID != 0)
            {
                if (entity.Status != Enum.Coupons.CouponComboine.Status.Freeze)
                {
                    var oldEntity = await GetConfigAsync(entity.MallID, entity.ID);
                    var flag = await CheckTimeOverlapConfig(oldEntity);
                    if (flag.Item1 == false)
                    {
                        return flag;
                    }
                }
                SetOperatorInfo(entity);
                await configRepository.ChangeStatus(entity);
                return new Tuple<bool, string>(true, null);
            }
            return new Tuple<bool, string>(false, null);
        }

        /// <summary>
        /// 检查时间重叠时的冲突 false则有冲突
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Tuple<bool, string>> CheckTimeOverlapConfig(CouponComboineConfig entity)
        {
            var list = await configRepository.GetTimeOverlapList(entity);
            foreach (var item in list)
            {
                var intersect = item.ShopIds.Intersect(entity.ShopIds);
                if (intersect != null && intersect.Count() > 0)
                {
                    return new Tuple<bool, string>(false, "与当前生效的规则冲突！");
                }
            }
            return new Tuple<bool, string>(true, null);

        }

        public async Task DeleteConfig(CouponComboineConfig entity)
        {
            await configRepository.Delete(entity);
        }


        public async Task<CouponComboineOrder> GetOrderAsync(long mallId, long id)
        {
            return await orderRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }

        public async Task<Tuple<List<CouponComboineOrder>, long>> GetOrderPageList(CouponComboineOrder entity, int pageIndex, int pageSize)
        {
            return await orderRepository.TupleList(entity, pageIndex: pageIndex, pageSize: pageSize);
        }
    }
}
