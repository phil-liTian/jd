using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 券中心 - 券附属规则表V2 异步仓储
    /// </summary>
    public class CouponAffiliateV2RepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<CouponAffiliateV2, long>
    {
        /// <summary>
        /// 获取一个新的主键ID
        /// </summary>
        /// <returns></returns>
        public async Task<long> CreateNewID()
        {
            return await CreateIncIDAsync();
        }

        #region 添加一条数据
        /// <summary>
        /// 添加一条数据
        /// </summary>
        /// <param name="entity">实体</param>
        /// <returns></returns>
        public async Task Add(CouponAffiliateV2 entity)
        {
            await InsertAsync(entity);
        }
        #endregion

        #region 根据UniqueID查询一条对应数据
        /// <summary>
        /// 根据UniqueID查询一条对应数据
        /// </summary>
        /// <param name="uniqueID">唯一ID</param>
        /// <returns></returns>
        public async Task<CouponAffiliateV2> GetByUniqueID(string uniqueID)
        {
            var filter = Filter.Where(x => x.UniqueID == uniqueID);
            return await GetAsync(filter);
        }
        #endregion

        /// <summary>
        /// 获取基础列的券附属模板信息列表
        /// </summary>
        /// <param name="cav2IDList">CAV2ID集合</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetPageList(List<long> cav2IDList)
        {
            var filter = Filter.Where(x => cav2IDList.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.CouponCenterRuleID).Include(x => x.CouponCenterRuleNo)
                .Include(x => x.SingleCosts).Include(x => x.Subsidy).Include(x => x.Subtitle)
                .Include(x => x.DiscountAmount).Include(x => x.InsteadMoney).Include(x => x.InsteadTime).Include(x => x.Deductible).Include(x => x.ReduceMoney)
                .Include(x => x.ExchangeInfo).Include(x => x.YouHuiInfo).Include(x => x.Desc)
                .Include(x => x.PartTimeList).Include(x => x.DPTList).Include(x => x.IsAllApplyBusiness).Include(x => x.ApplyChannelList).Include(x => x.UseDesc)
                .Include(x => x.GroupRuleNo).Include(x => x.ShopRuleNo).Include(x => x.DonationCount);
            return await GetListAsync(filter: filter, projection: projection);
        }

        ///// <summary>
        ///// 获取基础列的券附属模板信息列表【导出使用】
        ///// </summary>
        ///// <param name="cav2IDList">CAV2ID集合</param>
        ///// <returns></returns>
        //public async Task<List<CouponAffiliateV2>> GetExportList(List<long> cav2IDList)
        //{
        //    var filter = Filter.Where(x => cav2IDList.Contains(x.ID));
        //    var projection = Projection.Include(x => x.ID).Include(x => x.CouponCenterRuleID).Include(x => x.CouponCenterRuleNo)
        //        .Include(x => x.GroupRuleNo).Include(x => x.SingleCosts).Include(x => x.Subsidy).Include(x => x.Subtitle)
        //        .Include(x => x.DiscountAmount).Include(x => x.InsteadMoney).Include(x => x.InsteadTime).Include(x => x.Deductible)
        //        .Include(x => x.ReduceMoney).Include(x => x.ExchangeInfo).Include(x => x.YouHuiInfo).Include(x => x.Desc)
        //        .Include(x => x.PartTimeList).Include(x => x.DPTList).Include(x => x.IsAllApplyBusiness).Include(x => x.ApplyChannelList);
        //    return await GetListAsync(filter: filter, projection: projection);
        //}

        #region 获取券对应的模板编号列表
        /// <summary>
        /// 获取券对应的模板编号列表
        /// </summary>
        /// <param name="cav2IDs">CAV2ID集合</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetRuleNoList(IEnumerable<long> cav2IDs)
        {
            var filter = Filter.Where(x => cav2IDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.PlatformRuleNo)
                .Include(x => x.CouponCenterRuleNo).Include(x => x.GroupRuleNo);

            return await GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        /// <summary>
        /// 根据CAV2ID获取其对应的附属信息明细
        /// </summary>
        /// <param name="cav2ID">CAV2ID</param>
        /// <returns></returns>
        public async Task<CouponAffiliateV2> GetDetailByCAV2ID(long cav2ID)
        {
            var filter = Filter.Where(x => x.ID == cav2ID);
            return await GetAsync(filter);
        }
    }
}