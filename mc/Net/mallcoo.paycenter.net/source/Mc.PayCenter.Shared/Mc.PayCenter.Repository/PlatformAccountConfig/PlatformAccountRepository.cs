using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PlatformAccount;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PlatformAccountConfig
{
    [DependencyIoc(typeof(PlatformAccountRepository))]
    public class PlatformAccountRepository : BaseRepositoryAsync<PlatformAccount, long>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="account"></param>
        /// <param name="accountName"></param>
        /// <param name="accountState"></param>
        /// <param name="mallId"></param>
        /// <param name="appId"></param>
        /// <param name="subjectType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Entity.PlatformAccountConfig.PlatformAccount>, long>> GetPage(string account, string accountName, string accountState,
           long mallId, string subjectType, int pageIndex, int pageSize, List<long> accountIds, string businessTypeStr)
        {
            var filter = Filter.Empty;
            if (!string.IsNullOrEmpty(account))
                filter = Filter.And(filter,
                    Filter.Where(x => x.Account == account));
            if (!string.IsNullOrEmpty(accountName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.AccountName.Contains(accountName)));
            if (!string.IsNullOrEmpty(accountState))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.Status == (AccountState)int.Parse(accountState)));
            }
            else
            {
                filter = Filter.And(filter,
                  Filter.Where(x => x.Status != AccountState.Deleted));
            }
            if (!string.IsNullOrEmpty(subjectType))
                filter = Filter.And(filter,
                    Filter.Where(x => x.PlatformSubject == (PlatformSubjectType)int.Parse(subjectType)));
            if (mallId > 0)
                filter = Filter.And(filter,
                     Filter.Where(x => x.MallIdList.Contains(mallId)));

            if (accountIds != null && accountIds.Count > 0)
            {
                filter = Filter.And(filter,
                         Filter.Where(x => accountIds.Contains(x.ID)));
            }

            if (!string.IsNullOrEmpty(businessTypeStr))
            {
                var businessType = (ApplyCategories)int.Parse(businessTypeStr);
                if (businessType == ApplyCategories.WxBusinessCircle)
                {
                    filter = Filter.And(filter,
                Filter.Where(x => x.BusinessType == ApplyCategories.WxBusinessCircle));
                }
                else
                {
                    filter = Filter.And(filter,
               Filter.Where(x => x.BusinessType == ApplyCategories.WxBusinessCircle || !x.BusinessType.HasValue));
                }
            }
            var sort = Sort.Descending(nameof(PlatformAccount.ID));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<PlatformAccount>, long>(list, count);
        }


        public async Task<bool> ChangeStatus(long id, AccountState status, long uid, string userName)
        {
            var filter = Filter.Eq(nameof(PlatformAccount.ID), id);
            var update = Update.Set(nameof(PlatformAccount.Status), status)
                .Set(nameof(PlatformAccount.UpdatorId), uid).Set(nameof(PlatformAccount.Updator), userName).Set(nameof(PlatformAccount.UpdateTime), DateTime.Now);

            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }


        /// <summary>
        /// 更改营销活动版本号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAccountVersion(long id)
        {
            var filter = Filter.Eq(nameof(PlatformAccount.ID), id);
            var update = Update.Inc(nameof(PlatformAccount.Version), 1);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        /// <summary>
        /// 保存账号
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task SaveAccount(PlatformAccount entity)
        {
            UpdateDefinition<PlatformAccount> update = Update
                .Set(nameof(PlatformAccount.Account), entity.Account)
                .Set(nameof(PlatformAccount.AccountName), entity.AccountName)
                .Set(nameof(PlatformAccount.PlatformSubject), entity.PlatformSubject)
                .Set(nameof(PlatformAccount.Status), entity.Status)
                .Set(nameof(PlatformAccount.AppId), entity.AppId)
                .Set(nameof(PlatformAccount.ApiV3PayKey), entity.ApiV3PayKey)
                .Set(nameof(PlatformAccount.PayKey), entity.PayKey)
                .Set(nameof(PlatformAccount.Certificate), entity.Certificate)
                .Set(nameof(PlatformAccount.CertificatePwd), entity.CertificatePwd)
                .Set(nameof(PlatformAccount.UpdateTime), entity.UpdateTime)
                .Set(nameof(PlatformAccount.IsUsePayPub), entity.IsUsePayPub)
                .Set(nameof(PlatformAccount.PlatformPayPublicKey), entity.PlatformPayPublicKey)
                .Set(nameof(PlatformAccount.PlatformPayPubKeyId), entity.PlatformPayPubKeyId)
                .Inc(nameof(PlatformAccount.Version), 1);
            //更新账号扩展信息
            if (entity.BusinessType.HasValue && entity.BusinessType == ApplyCategories.WxBusinessCircle)
            {
                update = update.Set(nameof(PlatformAccount.AccountExtend), entity.AccountExtend);
            }
            var filter = Filter.And(Filter.Eq(nameof(PlatformAccount.ID), entity.ID));
            await this.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 根据MallId获取电商平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);
            var sort = Sort.Ascending(nameof(PlatformAccount.ID));
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 验证是否存在重复绑定
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsExistSameMallId(List<long> mallIds, PlatformAccount pAccount)
        {
            var filter = Filter.Where(l => l.ID != pAccount.ID && l.Status != AccountState.Deleted);
            filter = Filter.And(filter, Filter.AnyIn(nameof(PlatformAccount.MallIdList), mallIds));
            if (pAccount.BusinessType.HasValue && pAccount.BusinessType == ApplyCategories.WxBusinessCircle)
            {
               
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue));
            }                     
            var list = await base.GetListAsync(filter: filter);
            if (list != null && list.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }


        /// <summary>
        /// 根据MallId获取电商平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByMallIdAndType(long mallId, ApplyCategories businessType)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);

            if (businessType == ApplyCategories.WxBusinessCircle)
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusiness || !p.BusinessType.HasValue));
            }
            return await base.GetAsync(filter);
        }
        /// <summary>
        /// 根据mallId获取电商平台账号列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<PlatformAccount>> GetPlatformAccountsByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);
            return await base.GetListAsync(filter);
        }

    }
}
