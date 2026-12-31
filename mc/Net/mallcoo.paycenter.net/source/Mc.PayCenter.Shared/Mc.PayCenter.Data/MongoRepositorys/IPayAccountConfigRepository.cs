using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.PayAccountConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IPayAccountConfigRepository : IMongoRepository<PayAccountConfig, String>
    {
        Task InsertMany(IEnumerable<PayAccountConfig> configs);

        Task<List<PayAccountConfig>> GetCmbAccounts();
        Task changeCmbNewPubKey(string iD, string pubkey);
        Task<List<PayAccountConfig>> GetWxTradeAccounts(string mchId, int appId);
        /// <summary>
        /// 根据服务商商户号获取微信公众号
        /// </summary>
        /// <param name="parentMchId"></param>
        /// <returns></returns>
        Task<List<PayAccountConfig>> GetMpAccountsByParentMchId(string parentMchId);
        /// <summary>
        /// 获取微信商圈账号信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="appid"></param>
        /// <returns></returns>
        Task<List<PayAccountConfig>> GetWxTradeAccountsByMallIdAndAppId(long mallId, int appid);
    }
}
