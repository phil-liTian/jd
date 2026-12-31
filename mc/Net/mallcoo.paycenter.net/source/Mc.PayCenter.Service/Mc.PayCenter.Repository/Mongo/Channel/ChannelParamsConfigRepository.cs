using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys.PayChannels;
using Mc.PayCenter.Entity.PayChannels;
using Mc.PayCenter.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Channel
{
    /// <summary>
    /// 支付渠道账号和使用方式
    /// </summary>
    [DependencyIoc(typeof(IChannelParamsConfigRepository))]
    public class ChannelParamsConfigRepository : PayCenterBaseRepository<ChannelParamsConfig, long>, IChannelParamsConfigRepository
    {
        /// <summary>
        /// 查询支付渠道账号配置和使用方式
        /// </summary>
        /// <param name="channelId"></param>
        /// <returns></returns>
        public Task<ChannelParamsConfig> GetChannelParamsConfig(int channelId)
        {
            return this.GetAsync(l => l.ChannelEnum == channelId);
        }

        /// <summary>
        /// 获取支付渠道的配置数据
        /// </summary>
        /// <param name="channelEnumList"></param>
        /// <returns></returns>
        public Task<List<ChannelParamsConfig>> GetChannelParamsConfigList(List<int> channelEnumList)
        {
            var filter = Filter.Where(l => channelEnumList.Contains(l.ChannelEnum));
            return this.GetListAsync(filter);
        }
    }
}
