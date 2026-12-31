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
    [DependencyIoc(typeof(IUrlRouteConfigRepository))]
    public class UrlRouteConfigRepository : PayCenterBaseRepository<UrlRouteConfig, long>, IUrlRouteConfigRepository
    {
        /// <summary>
        /// 获取urlRoute规则
        /// </summary>
        /// <param name="channelEnum"></param>
        /// <returns></returns>
        public async Task<UrlRouteConfig> GetUrlRouteConfig(int channelEnum)
        {
            var filter = Filter.Eq(l=>l.ChannelEnum, channelEnum);
            return await this.GetAsync(filter).ConfigureAwait(false);
        }
    }
}
