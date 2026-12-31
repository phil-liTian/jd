using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户渠道支付账号仓储
    /// </summary>
    public interface IShopChannelPayAccountConfigRepository : IMongoRepository<ShopChannelPayAccountConfig, string>
    {
        /// <summary>
        /// 获取商户渠道支付账号配置列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        Task<List<ShopChannelPayAccountConfig>> GetChannelPayAccountConfigsByMchId(long mchId);

        /// <summary>
        /// 获取商户渠道支付账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        Task<List<ShopChannelPayAccountConfig>> GetListByMchIds(List<long> mchIds);
        /// <summary>
        /// 更新商户渠道支付账号配置表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        Task<bool> InsertOrUpdateApplyAccountConfig(ShopChannelPayAccountConfig config);

        /// <summary>
        /// 根据商户号获取商户渠道账号
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopNum"></param>
        /// <returns></returns>
        Task<ShopChannelPayAccountConfig> QueryShopChannelAccountByShopNum(int channel, string mchId, string shopNum);


        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchIds"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<ShopChannelPayAccountConfig>> GetListByMchIdsAndChannel(List<long> mchIds, int channel);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<List<ShopChannelPayAccountConfig>> GetByMchIdAndChannel(long mchId, int channel);
        /// <summary>
        /// 获取商户支付账号配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopChannelPayAccountConfig> GetShopPayAccountConfigById(string id);

    }
}
