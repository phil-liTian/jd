using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Repository
{
    /// <summary>
    /// 券中心 - 券附属模板表V2 异步仓储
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
            await InsertAsync(entity, WriteConcern.Acknowledged);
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
            var projection = Projection.Include(x => x.ID).Include(x => x.UniqueID);
            return await GetAsync(filter, projection, readPreference: ReadPreference.PrimaryPreferred);
        }
        #endregion

        #region 获取券对应的附属规则信息【核销接口专用】
        /// <summary>
        /// 获取券对应的附属规则信息【核销接口专用】
        /// </summary>
        /// <param name="cav2IDs">CardVoucherInfo.CAV2ID 列表</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetListForUse(IEnumerable<long> cav2IDs)
        {
            var affiliateFilter = Filter.Where(x => cav2IDs.Contains(x.ID));
            /*var affiliateProjection = Projection.Include(x => x.ID)
                .Include(x => x.CouponCenterRuleNo)
                .Include(x => x.Name)
                .Include(x => x.IsThirdVCode)
                .Include(x => x.Type)
                .Include(x => x.Verification)
                .Include(x => x.IsPwdForVerify)
                .Include(x => x.PartTimeList)
                .Include(x => x.DPTList)
                .Include(x => x.IsAllApplyBusiness)
                .Include(x => x.ApplyChannelList)
                .Include(x => x.Deductible);*/

            return await GetListAsync(affiliateFilter);
        }
        #endregion

        #region 根据CAV2ID获取券对应的附属信息
        /// <summary>
        /// 根据CAV2ID获取券对应的附属信息
        /// </summary>
        /// <param name="cav2ID">CardVoucherInfo.CAV2ID</param>
        /// <returns></returns>
        public async Task<CouponAffiliateV2> GetByCouponID(long cav2ID)
        {
            var filter = Filter.Where(x => x.ID == cav2ID);
            var projection = Projection.Exclude(x => x.CreateTime).Exclude(x => x.UpdateTime).Exclude(x => x.UpdateName).Exclude(x => x.UpdateID);

            return await GetAsync(filter, projection);
        }
        #endregion

        #region 获取券对应的附属规则信息【CheckVCode接口专用】
        /// <summary>
        /// 获取券对应的附属规则信息【CheckVCode接口专用】
        /// </summary>
        /// <param name="cav2ID">CardVoucherInfo.CAV2ID</param>
        /// <returns></returns>
        public async Task<CouponAffiliateV2> GetTopForCheckVCode(long cav2ID)
        {
            var filter = Filter.Where(x => x.ID == cav2ID);
            var projection = GetProjectionForCheckVCode();
            return await GetAsync(filter, projection);
        }

        /// <summary>
        /// 批量获取券对应的附属规则信息【CheckVCode接口专用】
        /// </summary>
        /// <param name="cav2IDs">CardVoucherInfo.CAV2ID 列表</param>
        /// <returns></returns>
        public async Task<List<CouponAffiliateV2>> GetListForCheckVCode(IEnumerable<long> cav2IDs)
        {
            var filter = Filter.Where(x => cav2IDs.Contains(x.ID));
            var projection = GetProjectionForCheckVCode();
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 获取券对应的附属规则信息的查询字段【CheckVCode接口专用】
        /// </summary>
        /// <returns></returns>
        private ProjectionDefinition<CouponAffiliateV2> GetProjectionForCheckVCode()
        {
            var projection = Projection
                .Include(x => x.ID)
                .Include(nameof(CouponAffiliateV2.Verification))
                .Include(nameof(CouponAffiliateV2.PartTimeList))
                .Include(nameof(CouponAffiliateV2.PlatformRuleID))
                .Include(nameof(CouponAffiliateV2.Type))
                .Include(nameof(CouponAffiliateV2.Name))
                .Include(nameof(CouponAffiliateV2.Subtitle))
                .Include(nameof(CouponAffiliateV2.DPTList))
                .Include(nameof(CouponAffiliateV2.ConsumerHotline))
                .Include(nameof(CouponAffiliateV2.UseDesc))
                .Include(nameof(CouponAffiliateV2.DiscountAmount))
                .Include(nameof(CouponAffiliateV2.InsteadTime))
                .Include(nameof(CouponAffiliateV2.ReduceMoney))
                .Include(nameof(CouponAffiliateV2.Deductible))
                .Include(nameof(CouponAffiliateV2.ExchangeInfo))
                .Include(nameof(CouponAffiliateV2.YouHuiInfo))
                .Include(nameof(CouponAffiliateV2.InsteadMoney))
                .Include(nameof(CouponAffiliateV2.Subsidy))
                .Include(nameof(CouponAffiliateV2.IsAllApplyBusiness))
                .Include(nameof(CouponAffiliateV2.ApplyChannelList))
                .Include(nameof(CouponAffiliateV2.Desc));

            return projection;
        }
        #endregion

        #region 根据CAV2ID获取完整实体（用于克隆）
        /// <summary>
        /// 根据CAV2ID获取完整实体（用于克隆）
        /// </summary>
        /// <param name="cav2ID">CardVoucherInfo.CAV2ID</param>
        /// <returns></returns>
        public async Task<CouponAffiliateV2> GetFullByCav2ID(long cav2ID)
        {
            var filter = Filter.Where(x => x.ID == cav2ID);
            return await GetAsync(filter);
        }
        #endregion

        #region 备注字段处理
        /// <summary>
        /// 给备注字段赋值
        /// </summary>
        /// <param name="cav2ID">CardVoucherInfo.CAV2ID</param>
        /// <param name="rn1"></param>
        /// <param name="rn2"></param>
        /// <param name="rn3"></param>
        /// <param name="rn4"></param>
        /// <returns></returns>
        public async Task SetRemarkNode(long cav2ID, RemarkNode rn1, RemarkNode rn2 = null, RemarkNode rn3 = null, RemarkNode rn4 = null)
        {
            var filter = Filter.Where(x => x.ID == cav2ID);
            var update = Update.Set(x => x.UpdateTime, DateTime.Now).Set(x => x.Remark1, rn1);
            if (rn2 != null)
            {
                update = update.Set(x => x.Remark2, rn2);
            }
            if (rn3 != null)
            {
                update = update.Set(x => x.Remark3, rn3);
            }
            if (rn4 != null)
            {
                update = update.Set(x => x.Remark4, rn4);
            }

            await UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 回滚给备注字段的赋值
        /// </summary>
        /// <param name="cav2IDs">CardVoucherInfo.CAV2ID 列表</param>
        /// <returns></returns>
        public async Task CancelSetRemarkNode(IEnumerable<long> cav2IDs)
        {
            var filter = Filter.Where(x => cav2IDs.Contains(x.ID));
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Remark1, null).Set(x => x.Remark2, null).Set(x => x.Remark3, null).Set(x => x.Remark4, null);

            await UpdateManyAsync(filter, update);
        }
        #endregion
    }
}