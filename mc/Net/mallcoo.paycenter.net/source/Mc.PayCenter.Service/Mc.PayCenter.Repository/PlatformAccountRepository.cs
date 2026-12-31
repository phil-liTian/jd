using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.PlatformAccount;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPlatformAccountRepository))]
    public class PlatformAccountRepository : PayCenterBaseRepository<PlatformAccount, long>, IPlatformAccountRepository
    {
        public async Task UpdatePlatformCert(PlatformAccount account)
        {
            var filter = Filter.Eq(nameof(PlatformAccount.ID), account.ID);
            var update = Update.Set(l => l.PayPlatformCertificate, account.PayPlatformCertificate)
                .Set(l => l.PayPlatformCertSerialNo, account.PayPlatformCertSerialNo)
                .Set(l => l.CertUpdateTime, DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByMallIdAsync(long mallId)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 根据mallId和类型获取平台账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByMallIdAndTypeAsync(long mallId, ApplyChannelType type)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);

            if (type == ApplyChannelType.WxBusinessCirclePay)
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => !p.BusinessType.HasValue || p.BusinessType == ApplyCategories.WxBusiness));
            }
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 根据Id和类型获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByIdAndTypeAsync(long id, ApplyChannelType type)
        {
            var filter = Filter.Where(l => l.ID == id && l.Status == AccountState.Enabled);

            if (type == ApplyChannelType.WxBusinessCirclePay)
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => !p.BusinessType.HasValue || p.BusinessType == ApplyCategories.WxBusiness));
            }
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 获取已启用电商平台账号列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<PlatformAccount>> GetPlatformAccountListAsync()
        {
            var filter = Filter.Where(l => l.Status == AccountState.Enabled && (!l.BusinessType.HasValue || l.BusinessType == ApplyCategories.WxBusiness));
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 根据mallId获取电商平台账号列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<PlatformAccount>> GetPlatformAccountListByMallId(long mallId)
        {
            var filter = Filter.Where(l => l.MallIdList.Contains(mallId) && l.Status == AccountState.Enabled);
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 根据进件类别获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="applyCategory"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByApplyCategory(long id, long mallId, ApplyCategories applyCategory)
        {
            var filter = Filter.Where(l => l.Status == AccountState.Enabled);
            if (id > 0)
            {
                filter = Filter.And(filter, Filter.Where(p => p.ID == id));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => p.MallIdList.Contains(mallId)));
            }

            if (applyCategory == ApplyCategories.WxBusinessCircle)
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType.HasValue && p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => !p.BusinessType.HasValue || p.BusinessType == ApplyCategories.WxBusiness));
            }
            return await base.GetAsync(filter);
        }
        /// <summary>
        /// 根据支付渠道获取平台账号
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<PlatformAccount> GetPlatformAccountByPayChannel(long id, long mallId, int channel)
        {
            var filter = Filter.Where(l => l.Status == AccountState.Enabled);
            if (id > 0)
            {
                filter = Filter.And(filter, Filter.Where(p => p.ID == id));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => p.MallIdList.Contains(mallId)));
            }
            if (channel == (int)PayChannel.WxBusinessCirclePay)
            {
                filter = Filter.And(filter, Filter.Where(p => p.BusinessType.HasValue && p.BusinessType == ApplyCategories.WxBusinessCircle));
            }
            else
            {
                filter = Filter.And(filter, Filter.Where(p => !p.BusinessType.HasValue || p.BusinessType == ApplyCategories.WxBusiness));
            }
            return await base.GetAsync(filter);
        }

    }
}