using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.Basic
{
    /// <summary>
    /// 投放渠道仓储
    /// </summary>
    public class PutInChannelRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<PutInChannel, long>
    {
        #region 获取投放渠道
        /// <summary>
        /// 获取投放渠道
        /// </summary>
        /// <param name="picID">投放渠道ID</param>
        /// <returns></returns>
        public async Task<PutInChannel> Get(long picID)
        {
            return await GetAsync(x => x.ID == picID);
        }
        #endregion

        #region 获取所有可用的投放渠道基础信息
        /// <summary>
        /// 获取所有可用的投放渠道基础信息
        /// </summary>
        /// <returns></returns>
        public async Task<List<PutInChannel>> GetList()
        {
            var filter = Filter.Where(x => x.State == State.Normal);
            var projection = Projection.Include(x => x.ID).Include(x => x.ChannelEnumValue);
            return await GetListAsync(filter, projection);
        }
        #endregion
    }
}
