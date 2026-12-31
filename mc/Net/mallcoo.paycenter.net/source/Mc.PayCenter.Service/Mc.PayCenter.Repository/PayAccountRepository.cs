using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IPayAccountConfigRepository))]
    public class PayAccountRepository : PayCenterBaseRepository<PayAccountConfig, String>, IPayAccountConfigRepository
    {
        public async Task InsertMany(IEnumerable<PayAccountConfig> configs)
        {
            foreach (var config in configs)
            {
                await InsertAsync(config);
            }
        }

        /// <summary>
        /// 查询所有的招商银行账号信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<PayAccountConfig>> GetCmbAccounts()
        {
            var filter = Filter.Where(l => l.AccountGroup.CmbPayAccount != null && !string.IsNullOrEmpty(l.AccountGroup.CmbPayAccount.BranchNo));
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 更新招行一网通的支付密钥
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="pubkey"></param>
        /// <returns></returns>
        public async Task changeCmbNewPubKey(string id, string pubKey)
        {
            var filter = Filter.Eq(nameof(PayAccountConfig.ID), id);
            var update = Update.Set(l => l.AccountGroup.CmbPayAccount.PublicKey, pubKey);
            await this.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 获取微信商圈账号信息
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<PayAccountConfig>> GetWxTradeAccounts(string mchId, int appId)
        {
            var filter = Filter.Where(l => l.AccountGroup.MpPay != null &&l.AccountGroup.MpPay.MchId== mchId && l.AppId == appId);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 根据服务商商户号获取微信公众号
        /// </summary>
        /// <param name="parentMchId"></param>
        /// <returns></returns>
        public async Task<List<PayAccountConfig>> GetMpAccountsByParentMchId(string parentMchId)
        {
            var filter = Filter.Where(l => l.AccountGroup.MpPay != null && l.AccountGroup.MpPay.IsSubAccount && !string.IsNullOrEmpty(l.AccountGroup.MpPay.ParentMchId)
                                       && l.AccountGroup.MpPay.ParentMchId== parentMchId);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取微信商圈账号信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        public async Task<List<PayAccountConfig>> GetWxTradeAccountsByMallIdAndAppId(long mallId,int appid)
        {
            var filter = Filter.Where(l => l.MallId == mallId && l.AppId == appid && l.AccountGroup.MpPay != null
            && !string.IsNullOrEmpty(l.AccountGroup.MpPay.MchId));
            return await GetListAsync(filter);
        }
    }
}
