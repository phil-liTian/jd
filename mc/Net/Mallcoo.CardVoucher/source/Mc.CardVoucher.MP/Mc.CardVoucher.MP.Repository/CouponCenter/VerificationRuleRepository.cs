using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 核销规则表 仓储
    /// </summary>
    public class VerificationRuleRepositoryAsync : CouponCenterRepositoryAsync_Mongo<VerificationRule, long>
    {
        #region 根据版本ID获取其对应的核销商户信息【单条】【批量】
        /// <summary>
        /// 根据版本ID集合获取对应的核销商户信息
        /// </summary>
        /// <param name="versionIDs">版本ID集合</param>
        /// <returns></returns>
        public async Task<List<VerificationRule>> GetListByVersionIDs(IEnumerable<long> versionIDs)
        {
            return await GetListAsync(x => versionIDs.Contains(x.ID));
        }
        /// <summary>
        /// 根据版本ID获取对应的核销信息
        /// </summary>
        /// <param name="versionID"></param>
        /// <returns></returns>
        public async Task<VerificationRule> GetByVersionID(long versionID)
        {
            return await GetAsync(x => x.ID == versionID);
        }
        #endregion

        #region 根据版本ID获取其对应的适用商场信息【批量】
        /// <summary>
        /// 根据版本ID获取其对应的适用商场信息【批量】
        /// </summary>
        /// <param name="versionIDs">版本ID集合</param>
        /// <returns></returns>
        public async Task<List<VerificationRule>> GetJoinMallListByIDs(IEnumerable<long> versionIDs)
        {
            var filter = Filter.Where(x => versionIDs.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.JoinMallList);

            return await GetListAsync(filter, projection);
        }
        #endregion

        #region 保存券模板中推送的核销商户信息
        /// <summary>
        /// 保存券模板中推送的核销商户信息
        /// </summary>
        /// <param name="vr">核销规则实体</param>
        /// <param name="isApplyToAll">是否全部变更（true：全部变更，false：以后新发出去的券变更）</param>
        /// <returns></returns>
        public async Task<VerificationRule> SaveRule(VerificationRule vr, bool isApplyToAll)
        {
            //没有则直接新增，有则做变更判断（直接获取最新的一个版本）
            var filter = Filter.Where(x => x.MallID == vr.MallID && x.PlatformID == vr.PlatformID && x.PlatformType == vr.PlatformType);
            var sort = Sort.Descending(x => x.ID);
            var data = await GetAsync(filter: filter, sort: sort, readPreference: ReadPreference.PrimaryPreferred);

            #region 1. 一个对应版本都没有，则直接新增一个版本
            if (data == null)
            {
                await InsertAsync(vr);
                return vr;
            }
            #endregion

            #region 2. 已经有版本存在，

            #region a. 如果要求应用到全部券，则直接变更已有的所有版本（不做新增）
            if (isApplyToAll)
            {
                var update = Update.Set(x => x.JoinMallList, vr.JoinMallList).Set(x => x.JoinShopList, vr.JoinShopList);
                await UpdateManyAsync(filter, update);

                data.JoinShopList = vr.JoinShopList;
                return data;
            }
            #endregion

            #region b. 如果要求以后新发出去的券变更，则可能要新增一个版本
            //判断核销商场或商户是否做了变更（如果没有变更，则更新当前版本（可能商户名称或Logo变了））
            if (JoinRepeat(data.JoinMallList, vr.JoinMallList, data.JoinShopList, vr.JoinShopList))
            {
                var update = Update.Set(x => x.JoinMallList, vr.JoinMallList).Set(x => x.JoinShopList, vr.JoinShopList);
                await UpdateOneAsync(x => x.ID == data.ID, update);
                return data;
            }
            //否则需要新增一个版本
            await InsertAsync(vr);
            return vr;
            #endregion

            #endregion
        }

        #region 判断核销商场/商户是否变更
        /// <summary>
        /// 判断核销商场是否变更
        /// </summary>
        /// <param name="oldJoinMallList">老的适用商场集合</param>
        /// <param name="newJoinMallList">后台最新编辑的适用商场集合</param>
        /// <returns>true：完全重复，false：有差异</returns>
        public bool JoinMallRepeat(List<JoinMall> oldJoinMallList, List<JoinMall> newJoinMallList)
        {
            if (oldJoinMallList == null) { oldJoinMallList = new List<JoinMall>(); }

            //新、老适用商场ID不一致的，则表示肯定有变更
            List<long> oldJoinMallIDList = oldJoinMallList.Select(x => x.ID).Distinct().ToList();
            List<long> newJoinMallIDList = newJoinMallList.Select(x => x.ID).Distinct().ToList();

            bool isRepeat = oldJoinMallIDList.All(newJoinMallIDList.Contains) && oldJoinMallIDList.Count == newJoinMallIDList.Count;

            return isRepeat;
        }

        /// <summary>
        /// 判断核销商户是否变更
        /// </summary>
        /// <param name="oldJoinShopList">老的的核销商户集合</param>
        /// <param name="newJoinShopList">后台最新编辑的核销商户集合</param>
        /// <returns>true：完全重复，false：有差异</returns>
        private bool JoinShopRepeat(List<JoinShop> oldJoinShopList, List<JoinShop> newJoinShopList)
        {
            if (oldJoinShopList == null) { oldJoinShopList = new List<JoinShop>(); }

            #region 核销商户是否变更判断
            List<long> oldJoinShopIDList = oldJoinShopList.Select(x => x.ID).Distinct().ToList();
            List<long> newJoinShopIDList = newJoinShopList.Select(x => x.ID).Distinct().ToList();

            return oldJoinShopIDList.All(newJoinShopIDList.Contains) && oldJoinShopIDList.Count == newJoinShopIDList.Count;
            #endregion
        }

        /// <summary>
        /// 判断核销商场/商户是否变更
        /// </summary>
        /// <param name="oldJoinMallList">老的适用商场集合</param>
        /// <param name="newJoinMallList">后台最新编辑的适用商场集合</param>
        /// <param name="oldJoinShopList">老的的核销商户集合</param>
        /// <param name="newJoinShopList">后台最新编辑的核销商户集合</param>
        /// <returns>true：完全重复，false：有差异</returns>
        private bool JoinRepeat(List<JoinMall> oldJoinMallList, List<JoinMall> newJoinMallList
            , List<JoinShop> oldJoinShopList, List<JoinShop> newJoinShopList)
        {
            //核销商场是否重复校验
            bool isRepeat = JoinMallRepeat(oldJoinMallList, newJoinMallList);
            if (!isRepeat) { return false; }

            return JoinShopRepeat(oldJoinShopList, newJoinShopList);
        }
        #endregion

        #endregion
    }
}
