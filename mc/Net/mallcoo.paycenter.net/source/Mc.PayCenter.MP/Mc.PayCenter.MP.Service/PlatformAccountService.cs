using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PlatformAccount;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Repository.PlatformAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 电商平台
    /// </summary>
    [DependencyIoc(typeof(PlatformAccountService))]
    public class PlatformAccountService
    {
        static PlatformAccountRepository _repository = GlobalAppContext.ServiceProvider.GetRequiredService<PlatformAccountRepository>();

        static AppIdBindConfigRepository _appIdRep = GlobalAppContext.ServiceProvider.GetRequiredService<AppIdBindConfigRepository>();
        //static PlatformAccountService _instance;

        static WxPayPlatformCertUpdateTaskRepository _certRepository=GlobalAppContext.ServiceProvider.GetRequiredService<WxPayPlatformCertUpdateTaskRepository>();

        //public static PlatformAccountService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(PlatformAccountService))
        //                _instance = new PlatformAccountService();
        //        }
        //        return _instance;
        //    }
        //}

        /// <summary>
        /// 分页获取电商平台账号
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
        public async Task<Tuple<List<PlatformAccount>, long>> GetPage(string account, string accountName, string accountState,
           long mallId, string appId, string subjectType, int pageIndex, int pageSize,string businessType)
        {
            List<long> accountIdList = new List<long>();
            if (!string.IsNullOrEmpty(appId))
            {
                var appIdBindConfigList = await _appIdRep.GetListByAppId(appId);
                accountIdList = appIdBindConfigList.Select(p => p.AccountId).Distinct().ToList();
            }
            return await _repository.GetPage(account, accountName, accountState, mallId, subjectType, pageIndex, pageSize, accountIdList, businessType);
        }
        /// <summary>
        /// 获取电商平台商户号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetById(long id)
        {
            return await _repository.GetAsync(id);
        }

        /// <summary>
        /// 新增平台账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task InserAccount(PlatformAccount account)
        {

            try
            {
                await _repository.InsertAsync(account);
            }
            catch (Exception ex)
            {

                var tt = ex.Message;
            }


        }

        public async Task SaveAppIdConfig(AppIdBindConfig config)
        {
            var origin = await _appIdRep.GetByAccountId(config.AccountId);
            if (origin != null)
            {
                config.Version = ++origin.Version;
            }
            await _appIdRep.UpdateOneAsync(x => x.AccountId == config.AccountId, config, true);
        }


        /// <summary>
        /// 保存账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task SaveAccount(PlatformAccount account, int InitVersion)
        {
            var origin = await _repository.GetAsync(account.ID);
            if (origin.Version != InitVersion)
            {
                throw new Exception("该电商平台商户号信息已变更，请刷新页面");
            }

            if (origin != null)
            {
                account.Version = ++origin.Version;
            }
            await _repository.SaveAccount(account);
        }

        /// <summary>
        /// 保存账号
        /// </summary>
        /// <param name="account"></param>
        /// <returns></returns>
        public async Task EditBindAppIdInfo(long accountId,List<long> mallIdList)
        {
            var account = await _repository.GetAsync(accountId);
            if (account != null)
            {
                account.Version += 1;
                account.MallIdList = new List<long>();
                account.MallIdList.AddRange(mallIdList);
                await _repository.UpdateOneAsync(x => x.ID == account.ID, account);
            }
            else
            {
                throw new Exception("电商平台账号为空");
            }   

        }

        /// <summary>
        /// 删除账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task Remove(long id, string updator, long userId)
        {


            var platFormAccount = await _repository.GetAsync(id);
            if (platFormAccount == null || platFormAccount.Status == AccountState.Deleted)
            {
                throw new Exception("该电商平台商户号不存在或已被删除");
            }
            var res = await _repository.ChangeStatus(id, AccountState.Deleted, userId, updator);
            if (res)
            {
                //更改版本号
                await _repository.UpdateAccountVersion(id);
            }
        }

        /// <summary>
        /// 获取绑定信息
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<AppIdBindConfig> GetAppIdConfigListByAccountId(long accountId)
        {
            return await _appIdRep.GetByAccountId(accountId);
        }

        /// <summary>
        /// 判断是否绑定相同的mallId
        /// </summary>
        /// <param name="mallIds"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> IsExistSameMallId(List<long> mallIds, PlatformAccount pAccount)
        {
            return await _repository.IsExistSameMallId(mallIds, pAccount);
        }

        /// <summary>
        /// 插入Task
        /// </summary>
        /// <param name="extTask"></param>
        /// <returns></returns>
        public async Task InsertWxPayPlatformCertTask(WxPayPlatformCertUpdateTask certTask)
        {
            await _certRepository.InsertAsync(certTask);
        }

        /// <summary>
        /// 根据mallId和业务类型获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByMallIdAndType(long mallId,ApplyCategories type)
        {
            return await _repository.GetPlatformAccountByMallIdAndType(mallId, type);
        }


        /// <summary>
        /// 根据mallId获取电商平台账号列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<PlatformAccount>> GetPlatformAccountsByMallId(long mallId)
        {
            return await _repository.GetPlatformAccountsByMallId(mallId);
        }

        /// <summary>
        /// 获取电商平台账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="businessType"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> QueryPAccountByMallIdAndType(long mallId, ApplyCategories businessType, long platformId = 0)
        {
            PlatformAccount account;
            var  businessTypes = new ApplyCategories[]{ ApplyCategories.WxBusinessCircle,ApplyCategories.WxBusiness };
            if (businessTypes.Contains(businessType))
            {
                if (platformId > 0)
                {
                    account = await _repository.GetAsync(platformId);
                }
                else
                {
                    account = await _repository.GetPlatformAccountByMallIdAndType(mallId, businessType);
                }

                if (account == null || account.BusinessType.HasValue&&account.BusinessType!=businessType)
                {
                    return null;
                }
                return account;
            }
            else
            {
                throw new Exception("平台账号不支持");
            }
        }
    }
}
