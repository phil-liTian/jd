using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 商户渠道支付账号仓储
    /// </summary>
    [DependencyIoc(typeof(IShopChannelPayAccountConfigRepository))]
    public class ShopChannelPayAccountConfigRepository : PayCenterBaseRepository<ShopChannelPayAccountConfig, string>, IShopChannelPayAccountConfigRepository
    {
        /// <summary>
        /// 获取商户支付账号配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopChannelPayAccountConfig> GetShopPayAccountConfigById(string id)
        {
            return await GetAsync(id);
        }
        /// <summary>
        /// 获取商户渠道支付账号配置列表
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetChannelPayAccountConfigsByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId && x.IsDel==false);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 获取商户渠道支付账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetListByMchIds(List<long> mchIds)
        {
            var filter = Filter.Where(l => mchIds.Contains(l.ShopAccountId));
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchIds"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetListByMchIdsAndChannel(List<long> mchIds,int channel)
        {
            var filter = Filter.Where(l => mchIds.Contains(l.ShopAccountId) && l.IsDel==false && l.Channel== channel);
            return await base.GetListAsync(filter);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<List<ShopChannelPayAccountConfig>> GetByMchIdAndChannel(long mchId, int channel)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId && x.IsDel == false && x.Channel == channel);
            return await GetListAsync(filter);
        }


        /// <summary>
        /// 更新商户渠道支付账号配置列表
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateApplyAccountConfig(ShopChannelPayAccountConfig config)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == config.ID, config, true)) != null;
        }

        /// <summary>
        /// 根据商户号获取商户渠道账号
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopNum"></param>
        /// <returns></returns>
        public async Task<ShopChannelPayAccountConfig> QueryShopChannelAccountByShopNum(int channel, string mchId, string shopNum)
        {
            var filter = Filter.Where(x => x.CustomerNum == mchId &&x.ShopNum==shopNum && x.Channel== channel);
            var projection =Projection.Include(nameof(ShopChannelPayAccountConfig.ShopAccountId));
            return await this.GetAsync(filter, projection);
        }


        public async Task<List<ShopChannelPayAccountConfig>> GetShopChannel(List<long> mchIds)
        {
            var filter = Filter.Where(l => mchIds.Contains(l.ShopAccountId));
            return await base.GetListAsync(filter);
        }
    }
}
